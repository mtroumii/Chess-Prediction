using System;

/// <summary>
/// Summary description for Class1
/// </summary>
using System;

using System;
using System.Globalization;
using System.Net.Http.Headers;

public class RowMove
{
    public string GameId { get; set; }
    public bool IsWhite { get; set; }
    public int Elo { get; set; }
    public string CurrentGame { get; set; }

    public string LastMove { get; set; }
    public bool IsBlack { get; set; }
    public int OpponentElo { get; set; }
    public bool IsWhiteTurn { get; set; }
    public bool IsPlayingAgainstSearchedOpponent { get; set; }
    public bool IsBlackTurn { get; set; }
    public double ChanceToWin { get; set; }
    public string Tournament { get; set; }
    public int MoveNumber { get; set; }
    public DateTime DateOfTournament { get; set; }
    public bool HasWon { get; set; }
    public bool HasLost { get; set; }
    public bool IsDraw { get; set; }
    public int HasInClock { get; set; }          // secondes, -1 = inconnu
    public int OpponentHasInClock { get; set; }  // secondes, -1 = inconnu
    public int OriginalClockTime { get; set; }   // secondes, -1 = inconnu
    public int IncrementalTime { get; set; }     // secondes, -1 = inconnu
    public int TimeTaken { get; set; }           // secondes, -1 = inconnu
    public string MovePlayed { get; set; }

    
       public static RowMove Parse(string record)
    {
        string[] p = record.Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (p.Length != 22)
            return Empty(); 
        RowMove move = new RowMove();
        //move.LastMove = p.Length > 0 ? p[21] : "";
        move.GameId = p[0].Trim();
        move.IsWhite = ToBool(p[1]);
        move.Elo = ToInt(p[2]);
        move.CurrentGame = p[3].Trim();
        move.IsBlack = ToBool(p[4]);
        move.OpponentElo = ToInt(p[5]);
        move.IsWhiteTurn = ToBool(p[6]);
        move.IsPlayingAgainstSearchedOpponent = ToBool(p[7]);
        move.IsBlackTurn = ToBool(p[8]);
        move.ChanceToWin = double.Parse(p[9].Trim(), CultureInfo.InvariantCulture);
        move.Tournament = p[10].Trim();
        move.MoveNumber = ToInt(p[11]);
        move.DateOfTournament = DateTime.Parse(p[12].Trim(), CultureInfo.GetCultureInfo("en-US"));
        move.HasWon = ToBool(p[13]);
        move.HasLost = ToBool(p[14]);
        move.IsDraw = ToBool(p[15]);
        move.HasInClock = ToInt(p[16]);
        move.OpponentHasInClock = ToInt(p[17]);
        move.OriginalClockTime = ToInt(p[18]);
        move.IncrementalTime = ToInt(p[19]);
        move.TimeTaken = ToInt(p[20]);
        move.MovePlayed = p[21].Trim();

        return move;
    
}

    public static RowMove Empty()
    {
        return new RowMove
        {
            GameId = "",
            IsWhite = false,
            Elo = 0,
            CurrentGame = "",
            IsBlack = false,
            OpponentElo = 0,
            IsWhiteTurn = false,
            IsPlayingAgainstSearchedOpponent = false,
            IsBlackTurn = false,
            ChanceToWin = 0,
            Tournament = "",
            MoveNumber = 0,
            DateOfTournament = DateTime.MinValue,
            HasWon = false,
            HasLost = false,
            IsDraw = false,
            HasInClock = 0,
            OpponentHasInClock = 0,
            OriginalClockTime = 0,
            IncrementalTime = 0,
            TimeTaken = 0,
            MovePlayed = ""
        };
    }



    public string ToRecord()
    {
        string[] p = new string[22];

        p[0] = GameId;
        p[1] = FromBool(IsWhite);
        p[2] = Elo.ToString();
        p[3] = CurrentGame;
        p[4] = FromBool(IsBlack);
        p[5] = OpponentElo.ToString();
        p[6] = FromBool(IsWhiteTurn);
        p[7] = FromBool(IsPlayingAgainstSearchedOpponent);
        p[8] = FromBool(IsBlackTurn);
        p[9] = ChanceToWin.ToString(CultureInfo.InvariantCulture);
        p[10] = Tournament;
        p[11] = MoveNumber.ToString();
        p[12] = DateOfTournament.ToString("d", CultureInfo.GetCultureInfo("en-US")); // ex: 12/2/2026
        p[13] = FromBool(HasWon);
        p[14] = FromBool(HasLost);
        p[15] = FromBool(IsDraw);
        p[16] = HasInClock.ToString();
        p[17] = OpponentHasInClock.ToString();
        p[18] = OriginalClockTime.ToString();
        p[19] = IncrementalTime.ToString();
        p[20] = TimeTaken.ToString();
        p[21] = MovePlayed;

        return string.Join(",", p);
    }







    private static string FromBool(bool value)
    {
        return value ? "1" : "0";
    }

    private static bool ToBool(string s) => s.Trim() == "1";

    private static int ToInt(string s) => int.Parse(s.Trim(), CultureInfo.InvariantCulture);
}