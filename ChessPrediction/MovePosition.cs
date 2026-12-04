using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YourProject.Models;

namespace ConsoleApp13
{
    public  class MovePosition
    {
        public static readonly string _projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        public static readonly string _csvPath = Path.Combine(_projectRoot, "chessData.csv");

        public static readonly string _gukeshExtractedPath = Path.Combine(_projectRoot, "extractedData", "gukeshExtractedData.csv");
        public static readonly string _sindarovExtractedPath = Path.Combine(_projectRoot, "extractedData", "sindarovExtractedData.csv");

        //gameId , isWhite , Elo  , CurrentGame ,  isBlack , OppenentElo , isWhiteTour , isBlackTour    ,
        //isPlayingagainstSearchedOppent ,
        // , chanceToWin , Tournament 
        //, moveNumber , dateOfTournamnet , hasWinned  , hasLosed  , isDraw ,
        //hasInClock , opponentHasInClock , 	originalClockTime ,
        //, incrementalTime , TimeTaked , movePlayed


        private static readonly object _lock = new object();
        private static StreamWriter _writer;

        public static void OpenCsv(string filePlayerName)
        {
            switch (filePlayerName)
            {
                case "Gukesh D": 


            // FileShare.ReadWrite : Excel ou un antivirus peuvent lire sans bloquer
            var fs1 = new FileStream(_gukeshExtractedPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            _writer = new StreamWriter(fs1) { AutoFlush = false };
                    break;
                case "Sindarov, Javokhir":


                    // FileShare.ReadWrite : Excel ou un antivirus peuvent lire sans bloquer
                    var fs2 = new FileStream(_sindarovExtractedPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                    _writer = new StreamWriter(fs2) { AutoFlush = false };
                    break;
            }
        }

        public static void CloseCsv(string filePlayerName)
        {
            _writer?.Dispose();
            _writer = null;
        }

        public void Save(string player)
        {

            lock (_lock)
            {
                _writer.WriteLine(this.ToRecord());
            }
        }


        public string gameId { get; set; }
        public bool  isWhite { get; set; }

        public int Elo { get; set; }
        public IEnumerable<MoveInfo> CurrentGame { get; set; }

        public bool isBlack { get; set; }
        public int oppenentElo  { get; set; }
        public bool isWhiteTour { get; set; }
        public bool isPlayingagainstSearchedOppent { get; set; }
  
        public decimal chanceToWin { get; set; }
        public string Tournament { get; set; }
        public int moveNumber { get; set; }
        public DateTime dateOfTheTournamnet { get; set; }
        public bool hasWinned { get; set; }
        public bool hasLosed { get; set; }
        public bool isDraw { get; set; }
        public int   hasInClock { get; set; }
        public int   opponentHasInClock { get; set; }
        public int originalClockTime { get; set; }
        public int incrementalTime { get; set; }

     

        public int TimeTaked { get; set; }
        public string movePlayed { get; set; }

        public static void Save(MovePosition @this)
        {
            string Record = "";
            Record += @this.gameId;
            Record += " , ";
            Record +=  utils.getValueFromBool( @this.isWhite) ;
            Record += " , ";

            Record += @this.Elo;
            Record += " , ";

            //gameId  , isWhite , Elo , CurrentGame , isBlack , oppenentElo  , isPlayingagainstSearchedOppent ,  isWhiteTour , 

            // isPlayingagainstSearchedOppent  , isBlackPosition , chanceToWin ,  
            //Tournament , moveNumber , dateOfTournamnet , hasWineed , hasLosed , isDraw , hasInClcok , oppenentHasInClcok , 
            //originalClockTime  , 
            //incrementalTime , TimeTaked , movePlayed

            Record += utils.getGameInStringFormat(@this.CurrentGame.ToList());
            Record += " , ";

            Record +=  utils.getValueFromBool( @this.isBlack) ;
            Record += " , ";

            Record += @this.oppenentElo;
            Record += " , ";



            Record += utils.getValueFromBool(@this.isWhiteTour);
            Record += " , ";


            Record += utils.getValueFromBool(@this.isPlayingagainstSearchedOppent);
            Record += " , ";

       

            Record += utils.getValueFromBool(!@this.isWhiteTour);
            Record += " , ";
            //Tournament , moveNumber , dateOfTournamnet , hasWineed , hasLosed , isDraw , hasInClcok , oppenentHasInClcok , 
               //originalClockTime  , 

           

            Record += @this.chanceToWin;
            Record += " , ";

            Record += @this.Tournament;
            Record += " , ";

            Record += @this.moveNumber;
            Record += " , ";

            Record += @this.dateOfTheTournamnet;
            Record += " , ";


            Record += utils.getValueFromBool(@this.hasWinned);
            Record += " , ";


            Record += utils.getValueFromBool(@this.hasLosed);
            Record += " , ";


            Record += utils.getValueFromBool(@this.isDraw);
            Record += " , ";


            Record += @this.hasInClock;
            Record += " , ";


            Record += @this.opponentHasInClock;
            Record += " , ";


            Record += @this.originalClockTime;
            Record += " , ";


            //incrementalTime , TimeTaked , movePlayed

            Record += @this.incrementalTime;
            Record += " , ";

            Record += @this.TimeTaked;
            Record += " , ";

            Record += @this.movePlayed; 

            File.AppendAllText(_csvPath, Record);


        }



        //public void Save()
        //{
        //    string Record = "";
        //    Record += this.gameId;
        //    Record += " , ";
        //    Record += utils.getValueFromBool(this.isWhite);
        //    Record += " , ";

        //    Record += this.Elo;
        //    Record += " , ";



        //    List<MoveInfo> moves = this.CurrentGame == null ? new List<MoveInfo>() : this.CurrentGame.ToList(); 
        //    Record += utils.getGameInStringFormat(moves);
        //   //Console.WriteLine(utils.getGameInStringFormat(moves));
        //    Record += " , ";

        //    Record += utils.getValueFromBool(this.isBlack);
        //    Record += " , ";

        //    Record += this.oppenentElo;
        //    Record += " , ";


        //    Record += utils.getValueFromBool(this.isWhite);
        //    Record += " , ";

        //    Record += utils.getValueFromBool(this.isPlayingagainstSearchedOppent);
        //    Record += " , ";

        //    Record += utils.getValueFromBool(this.isWhite);
        //    Record += " , ";

        //    Record += utils.getValueFromBool(this.isBlack);
        //    Record += " , ";

        //    Record += this.chanceToWin;
        //    Record += " , ";

        //    Record += this.Tournament;
        //    Record += " , ";

        //    Record += this.moveNumber;
        //    Record += " , ";

        //    Record += this.dateOfTheTournamnet;
        //    Record += " , ";


        //    Record += utils.getValueFromBool(this.hasWinned);
        //    Record += " , ";


        //    Record += utils.getValueFromBool(this.hasLosed);
        //    Record += " , ";


        //    Record += utils.getValueFromBool(this.isDraw);
        //    Record += " , ";


        //    Record += this.hasInClock;
        //    Record += " , ";


        //    Record += this.opponentHasInClock;
        //    Record += " , ";


        //    Record += this.originalClockTime;
        //    Record += " , ";


        //    Record += this.incrementalTime;
        //    Record += " , ";

        //    Record += this.TimeTaked;
        //    Record += " , ";

        //    Record += this.movePlayed;


        //    File.AppendAllText(_csvPath, Record + Environment.NewLine);

        //}

        public string ToRecord()

        {
            string Record = "";
            Record += this.gameId;
            Record += " , ";
            Record += utils.getValueFromBool(this.isWhite);
            Record += " , ";

            Record += this.Elo;
            Record += " , ";

            //gameId  , isWhite , Elo , isBlack , oppenentElo  , isPlayingagainstSearchedOppent ,  isWhiteTour , 

            // isPlayingagainstSearchedOppent  , isBlackPosition , chanceToWin ,  
            //Tournament , moveNumber , dateOfTournamnet , hasWineed , hasLosed , isDraw , hasInClcok , oppenentHasInClcok , 
            //originalClockTime  , 
            //incrementalTime , TimeTaked , movePlayed

            Record += utils.getGameInStringFormat(this.CurrentGame.ToList());
            Record += " , ";

            Record += utils.getValueFromBool(this.isBlack);
            Record += " , ";

            Record += this.oppenentElo;
            Record += " , ";



            Record += utils.getValueFromBool(this.isWhiteTour);
            Record += " , ";


            Record += utils.getValueFromBool(this.isPlayingagainstSearchedOppent);
            Record += " , ";



            Record += utils.getValueFromBool(!this.isWhiteTour);
            Record += " , ";
            //Tournament , moveNumber , dateOfTournamnet , hasWineed , hasLosed , isDraw , hasInClcok , oppenentHasInClcok , 
            //originalClockTime  , 



            Record += this.chanceToWin;
            Record += " , ";

            Record += this.Tournament;
            Record += " , ";

            Record += this.moveNumber;
            Record += " , ";

            Record += this.dateOfTheTournamnet;
            Record += " , ";


            Record += utils.getValueFromBool(this.hasWinned);
            Record += " , ";


            Record += utils.getValueFromBool(this.hasLosed);
            Record += " , ";


            Record += utils.getValueFromBool(this.isDraw);
            Record += " , ";


            Record += this.hasInClock;
            Record += " , ";


            Record += this.opponentHasInClock;
            Record += " , ";


            Record += this.originalClockTime;
            Record += " , ";


            //incrementalTime , TimeTaked , movePlayed

            Record += this.incrementalTime;
            Record += " , ";

            Record += this.TimeTaked;
            Record += " , ";

            Record += this.movePlayed;
            return Record; 
        }
        public static void SaveAll(IEnumerable<MovePosition> positions)
        { 
            File.AppendAllLines(_csvPath, positions.Select(p => p.ToRecord()));
        }
        public MovePosition getMovePositionFromDTO(MoveInfoDTO dto)
        {
            var copy = (MovePosition)this.MemberwiseClone();

            // Propriétés qui changent à chaque coup
            copy.TimeTaked = dto.TimeTaked;               // adaptez les noms à votre DTO
            copy.hasInClock = dto.hasInClock;
            copy.opponentHasInClock = dto.opponentHasInClock;
            copy.chanceToWin = dto.chanceToWin;
            copy.movePlayed = dto.movePlayed;
            copy.CurrentGame = new List<MoveInfo>(dto.moveInfos);     // copie de la liste

            return copy;
        }
 
    }
}