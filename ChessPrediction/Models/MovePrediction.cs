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
        [ColumnName("PredictedLabel")] public string PredictedMove { get; set; }
        public float[] Score { get; set; }
    }
}
