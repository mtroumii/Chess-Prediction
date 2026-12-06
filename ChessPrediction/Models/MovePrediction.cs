using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public class MovePrediction
    {
        // Colonne créée par MapKeyToValue("PredictedMove", "PredictedLabel")
        [ColumnName("PredictedMove")]
        public string PredictedMove { get; set; }

        public float[] Score { get; set; }
    }
}
