using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.Models
{
    using Microsoft.ML;
    using Microsoft.ML.Data;

    public class MovePredictor
    {
        private readonly PredictionEngine<MoveData, MovePrediction> _engine;
        private readonly string[] _coups;

        public MovePredictor(string modelPath)
        {
            var ml = new MLContext();
            ITransformer model = ml.Model.Load(modelPath, out _);
            _engine = ml.Model.CreatePredictionEngine<MoveData, MovePrediction>(model);

            // Noms des coups, dans le même ordre que le tableau Score
            VBuffer<ReadOnlyMemory<char>> names = default;
            _engine.OutputSchema["Score"].GetSlotNames(ref names);
            _coups = names.DenseValues().Select(n => n.ToString()).ToArray();
        }

        // Le coup le plus probable
        public string PredictBest(MoveData situation)
        {
            return _engine.Predict(situation).PredictedMove;
        }

        // Les n meilleurs coups avec leur probabilité
        public List<(string Coup, float Proba)> PredictTop(MoveData situation, int n = 3)
        {
            var r = _engine.Predict(situation);
            return r.Score
                .Select((p, i) => (Coup: _coups[i], Proba: p))
                .OrderByDescending(x => x.Proba)
                .Take(n)
                .ToList();
        }
    }
}
