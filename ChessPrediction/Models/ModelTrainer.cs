using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.IO;

namespace ConsoleApp13.Models
{
    public static class ModelTrainer
    {
        // Racine du projet : adaptez si besoin
        private static readonly string projectRoot =
            @"C:\Users\troum\source\repos\ChessPrediction\ChessPrediction";

        public static void TrainSindarovModel(string modelPath) =>
            Train(Path.Combine(projectRoot, "cleanedData", "sindarovCleanedData.csv"), modelPath);

        public static void TrainGukeshModel(string modelPath) =>
            Train(Path.Combine(projectRoot, "cleanedData", "gukeshCleanedData.csv"), modelPath);

        private static void Train(string csvPath, string modelPath)
        {
            if (string.IsNullOrWhiteSpace(modelPath))
                throw new ArgumentException("Le chemin du modèle est vide.", nameof(modelPath));
            if (!File.Exists(csvPath))
                throw new FileNotFoundException("CSV introuvable", csvPath);

            var ml = new MLContext(seed: 1);

            // 1. Chargement
            IDataView data = ml.Data.LoadFromTextFile<MoveData>(
                csvPath, hasHeader: true, separatorChar: ',', allowQuoting: true);

            // 2. Séparation train/test par partie (pas de fuite entre les coups d'une même partie)
            data = ml.Transforms.Conversion
                .MapValueToKey("GameIdKey", nameof(MoveData.GameId))
                .Fit(data).Transform(data);

            var split = ml.Data.TrainTestSplit(data, testFraction: 0.2,
                samplingKeyColumnName: "GameIdKey");

            // 3. Pipeline
            var pipeline =
                ml.Transforms.Conversion.MapValueToKey("Label", nameof(MoveData.MovePlayed))

                .Append(ml.Transforms.Conversion.ConvertType("IsWhiteF", nameof(MoveData.IsWhite), DataKind.Single))
                .Append(ml.Transforms.Conversion.ConvertType("VsSearchedF",
                    nameof(MoveData.IsPlayingAgainstSearchedOpponent), DataKind.Single))

                .Append(ml.Transforms.Categorical.OneHotEncoding("TournamentEnc", nameof(MoveData.Tournament)))

                .Append(ml.Transforms.Text.TokenizeIntoWords("GameTokens", nameof(MoveData.CurrentGame)))
                .Append(ml.Transforms.Conversion.MapValueToKey("GameTokens"))
                .Append(ml.Transforms.Text.ProduceHashedNgrams(
                    outputColumnName: "GameFeat",
                    inputColumnName: "GameTokens",
                    numberOfBits: 12,
                    ngramLength: 3,
                    useAllLengths: true))

                .Append(ml.Transforms.Concatenate("Features",
                    "IsWhiteF", "VsSearchedF", "TournamentEnc", "GameFeat",
                    nameof(MoveData.Elo), nameof(MoveData.OpponentElo),
                    nameof(MoveData.MoveNumber),
                    nameof(MoveData.HasInClock), nameof(MoveData.OpponentHasInClock),
                    nameof(MoveData.OriginalClockTime), nameof(MoveData.IncrementalTime)))
                .Append(ml.Transforms.NormalizeMinMax("Features"))

                .Append(ml.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                    labelColumnName: "Label", featureColumnName: "Features"))

                .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedMove", "PredictedLabel"));

            // 4. Entraînement
            Console.WriteLine("Entraînement...");
            ITransformer model = pipeline.Fit(split.TrainSet);

            // 5. Évaluation
            var metrics = ml.MulticlassClassification.Evaluate(model.Transform(split.TestSet));
            Console.WriteLine($"Précision : {metrics.MicroAccuracy:P1}");
            Console.WriteLine($"Log-loss  : {metrics.LogLoss:F3}");

            // 6. Sauvegarde
            string fullPath = Path.GetFullPath(modelPath);
            string? folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);

            ml.Model.Save(model, split.TrainSet.Schema, fullPath);
            Console.WriteLine($"Modèle sauvegardé : {File.Exists(fullPath)} -> {fullPath}");
        }
    }
}