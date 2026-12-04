using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public  class MoveData

    {
        [LoadColumn(0)] public string GameId { get; set; }
        [LoadColumn(1)] public bool IsWhite { get; set; }
        [LoadColumn(2)] public float Elo { get; set; }
        [LoadColumn(3)] public string CurrentGame { get; set; }
        //[LoadColumn(4)]    public string LastMove { get; set; }
        [LoadColumn(4)] public bool IsBlack { get; set; }
        [LoadColumn(5)] public float OpponentElo { get; set; }
        [LoadColumn(6)] public bool IsWhiteTour { get; set; }
        [LoadColumn(7)] public bool IsPlayingAgainstSearchedOpponent { get; set; }
        [LoadColumn(8)] public bool IsBlackTour { get; set; }
        [LoadColumn(9)] public float ChanceToWin { get; set; }
        [LoadColumn(10)] public string Tournament { get; set; }
           
        [LoadColumn(11)] public float MoveNumber { get; set; }
        [LoadColumn(12)] public string DateOfTournament { get; set; }
        //[LoadColumn(13)] public bool HasWinned { get; set; }
        //[LoadColumn(14)] public bool HasLosed { get; set; }
        //[LoadColumn(15)] public bool IsDraw { get; set; }
        [LoadColumn(16)] public float HasInClock { get; set; }
        [LoadColumn(17)] public float OpponentHasInClock { get; set; }
        [LoadColumn(18)] public float OriginalClockTime { get; set; }
        [LoadColumn(19)] public float IncrementalTime { get; set; }
        //[LoadColumn(20)] public float TimeTaked { get; set; }
        [LoadColumn(21)] public string MovePlayed { get; set; }
    }
}
