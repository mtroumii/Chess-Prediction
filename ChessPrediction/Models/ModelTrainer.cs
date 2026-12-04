using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Text;

namespace ConsoleApp13.Models
{

    public class ModelTrainer
    {
        private static readonly string _GukeshFolderName = "gukeshCleanedData.csv";
        private static readonly string _SindarovFolderName = "sindarovCleanedData.csv";


        private static string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        public static void TrainGukeshModel(string modelPath)
        {
            var ml = new MLContext(seed: 1);
            string csvPath = Path.Combine(projectRoot, "cleanedData", _GukeshFolderName);
            // 1. Chargement
            IDataView data = ml.Data.LoadFromTextFile<MoveData>(
                csvPath, hasHeader: true, separatorChar: ',', allowQuoting: true);

            // 2. Clé numérique par partie, pour séparer train/test par GameId
            data = ml.Transforms.Conversion
                .MapValueToKey("GameIdKey", nameof(MoveData.GameId))
                .Fit(data).Transform(data);

            var split = ml.Data.TrainTestSplit(data, testFraction: 0.2,
                samplingKeyColumnName: "GameIdKey");

            // 3. Pipeline
            var pipeline =
    // Calcul du dernier coup à partir de la chaîne "e4 e5 Nf3"
    ml.Transforms.CustomMapping<CurrentGameInput, LastMoveOutput>(
        (input, output) =>
        {
            string[] moves = (input.CurrentGame ?? "")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            output.LastMove = moves.Length > 0 ? moves[^1] : "START";
        },
        contractName: null)

    .Append(ml.Transforms.Conversion.MapValueToKey("Label", nameof(MoveData.MovePlayed)))

    .Append(ml.Transforms.Conversion.ConvertType("IsWhiteF", nameof(MoveData.IsWhite), DataKind.Single))
    .Append(ml.Transforms.Conversion.ConvertType("VsSearchedF",
        nameof(MoveData.IsPlayingAgainstSearchedOpponent), DataKind.Single))

    .Append(ml.Transforms.Categorical.OneHotEncoding("TournamentEnc", nameof(MoveData.Tournament)))

    // Dernier coup -> encodage
    .Append(ml.Transforms.Categorical.OneHotHashEncoding("LastEnc", "LastMove"))

    // Votre partie n-grams, inchangée
    .Append(ml.Transforms.Text.TokenizeIntoWords("GameTokens", nameof(MoveData.CurrentGame)))
    .Append(ml.Transforms.Conversion.MapValueToKey("GameKeys", "GameTokens"))
    .Append(ml.Transforms.Text.ProduceNgrams("GameFeat", "GameKeys",
        ngramLength: 3, useAllLengths: true,
        weighting: NgramExtractingEstimator.WeightingCriteria.Tf))

    .Append(ml.Transforms.Concatenate("Features",
        "GameFeat", "LastEnc", "IsWhiteF", "VsSearchedF", "TournamentEnc",
        nameof(MoveData.Elo), nameof(MoveData.OpponentElo), nameof(MoveData.MoveNumber)))

    .Append(ml.MulticlassClassification.Trainers.SdcaMaximumEntropy())
    .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));



            // 4. Entraînement
            ITransformer model = pipeline.Fit(split.TrainSet);

            var transformedData = model.Transform(split.TrainSet);

            Console.WriteLine(transformedData.Schema["Features"].Type);
            // 5. Évaluation sur les parties jamais vues
            var metrics = ml.MulticlassClassification.Evaluate(model.Transform(split.TestSet));
            Console.WriteLine($"Précision : {metrics.MicroAccuracy:P1}");
            Console.WriteLine($"Log-loss  : {metrics.LogLoss:F3}");

            // 6. Sauvegarde
            Directory.CreateDirectory(Path.GetDirectoryName(modelPath) ?? ".");
            ml.Model.Save(model, split.TrainSet.Schema, modelPath);
        }
        public static void TrainSindarovModel(string modelPath)
        {
            var ml = new MLContext(seed: 1);
            string csvPath = Path.Combine(projectRoot, "cleanedData", _SindarovFolderName);

            // 1. Chargement
            IDataView data = ml.Data.LoadFromTextFile<MoveData>(
                csvPath, hasHeader: true, separatorChar: ',', allowQuoting: true);

            // 2. Clé numérique par partie, pour séparer train/test par GameId
            data = ml.Transforms.Conversion
                .MapValueToKey("GameIdKey", nameof(MoveData.GameId))
                .Fit(data).Transform(data);

            var split = ml.Data.TrainTestSplit(data, testFraction: 0.2,
                samplingKeyColumnName: "GameIdKey");

            // 3. Pipeline
            var pipeline =
                // Cible : le coup joué
                ml.Transforms.Conversion.MapValueToKey("Label", nameof(MoveData.MovePlayed))

                // Booléens -> 0/1
                .Append(ml.Transforms.Conversion.ConvertType("IsWhiteF", nameof(MoveData.IsWhite), DataKind.Single))
                .Append(ml.Transforms.Conversion.ConvertType("VsSearchedF",
                    nameof(MoveData.IsPlayingAgainstSearchedOpponent), DataKind.Single))

                // Tournoi -> one-hot
                .Append(ml.Transforms.Categorical.OneHotEncoding("TournamentEnc", nameof(MoveData.Tournament)))

                // Coups déjà joués : texte -> mots -> clés -> n-grammes de 1 à 3 coups
                .Append(ml.Transforms.Text.TokenizeIntoWords("GameTokens", nameof(MoveData.CurrentGame)))
                .Append(ml.Transforms.Conversion.MapValueToKey("GameTokens"))
                .Append(ml.Transforms.Text.ProduceHashedNgrams(
                    outputColumnName: "GameFeat",
                    inputColumnName: "GameTokens",
                    numberOfBits: 12,
                    ngramLength: 3,
                    useAllLengths: true))

                // Construction de la colonne Features (manquait)
                .Append(ml.Transforms.Concatenate("Features",
                    "IsWhiteF", "VsSearchedF", "TournamentEnc", "GameFeat"))
                .Append(ml.Transforms.NormalizeMinMax("Features"))

                // Algorithme
                .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                    labelColumnName: "Label", featureColumnName: "Features"))

                // Coup lisible dans une AUTRE colonne : PredictedLabel reste de type clé
                .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedMove", "PredictedLabel"));

            // 4. Entraînement
            ITransformer model = pipeline.Fit(split.TrainSet);

            // 5. Évaluation sur les parties jamais vues
            var metrics = ml.MulticlassClassification.Evaluate(model.Transform(split.TestSet));
            Console.WriteLine($"Précision : {metrics.MicroAccuracy:P1}");
            Console.WriteLine($"Log-loss  : {metrics.LogLoss:F3}");

            // 6. Sauvegarde
            Directory.CreateDirectory(Path.GetDirectoryName(modelPath) ?? ".");
            ml.Model.Save(model, split.TrainSet.Schema, modelPath);
        }
    }

}