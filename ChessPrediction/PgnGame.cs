using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp13;
using YourProject.Models;
namespace ConsoleApp13
{
    public class PgnGame
    {
        public Dictionary<string, string> Tags { get; init; } = new();
        public List<MoveInfo> Moves { get; init; } = new();

         

        public (int, int) timeControl
        {
            get
            {
                try
                {
                    return utils.getTimeControl(Tags["TimeControl"]);
                }
                catch (Exception)
                {
                    return (0, 0); // valeur par défaut
                }
            }
        }

        public string White => Tags["White"];
        public string Black => Tags["Black"];
        public string Result => Tags["Result"];
        public string Event => Tags["Event"];

        public int WhiteClock => utils.getTimeFromTimeControl(Tags["WhiteClock"]);


        public int BlackClock => utils.getTimeFromTimeControl(Tags["BlackClock"]); 


        public int WhiteElo => int.Parse(Tags["WhiteElo"]);
        public int BlackElo => int.Parse(Tags["BlackElo"]);
        public DateOnly Date => DateOnly.ParseExact(Tags["Date"], "yyyy.MM.dd", CultureInfo.InvariantCulture);







        public List<MovePosition> GetMovePositions(string playerBaseName)
        {

            //Returned Value  ;
            List<MovePosition> movePositions = new List<MovePosition>();


            string gameId = utils.getGameId(); 
            int moveCount =  Moves.Count ;
            MovePosition movePosition = new MovePosition();

            movePosition.gameId = gameId;
            movePosition.isWhite = White == playerBaseName;
            movePosition.isBlack = !movePosition.isWhite;



            movePosition.Elo = WhiteElo;
            movePosition.oppenentElo = BlackElo;
            string oppennetName = utils.getPlayersName()[(utils.getPlayersName().IndexOf(playerBaseName) + 1 ) % 2];
            movePosition.isPlayingagainstSearchedOppent = oppennetName == playerBaseName;
            

            movePosition.hasWinned = (movePosition.isWhite && Result == "1-0") ||
                (movePosition.isBlack && Result == "0-1"); 

            movePosition.hasLosed = (movePosition.isWhite && Result == "0-1") ||
                (movePosition.isBlack && Result == "1-0");

            movePosition.isDraw = Result == "1/2-1/2";


            movePosition.Tournament = Event;

            movePosition.originalClockTime = timeControl.Item1;
            movePosition.incrementalTime = timeControl.Item2;



            movePosition.hasInClock = movePosition.isWhite ? WhiteClock : BlackClock; 

            movePosition.opponentHasInClock = movePosition.isWhite ? BlackClock : WhiteClock;

            int timeTaked = 0;
            int HasInClock = 0;
            string movePlayed = " ";
            int opponentHasInClock = 0;
            decimal chanceToWin  = 50 ;
            double chanceBlancs = 50; 

            List <MoveInfo> CurrentGame = new List<MoveInfo>();
            using (var engine = new ChessEngine(@"C:\stockfish\stockfish.exe", depth: 15))

            {
                for (int moveIndex = 0; moveIndex < moveCount; moveIndex++)
                {

                    //Setting The Right Proprieties
                    timeTaked = utils.getTimeFromTimeControl(Moves[moveIndex].TimeSpent);
                    HasInClock = moveIndex - 2 < 0 ? movePosition.originalClockTime : utils.getTimeFromTimeControl(Moves[moveIndex - 2].ClockAfter);
                    movePlayed = Moves[moveIndex].San;
                    opponentHasInClock = moveIndex + 1 == moveCount ? movePosition.isWhite ? WhiteClock : BlackClock : utils.getTimeFromTimeControl(Moves[moveIndex + 1].ClockAfter);

                    MoveInfoDTO moveInfoDTO = new MoveInfoDTO(timeTaked, new List<MoveInfo>(CurrentGame), HasInClock, opponentHasInClock, chanceToWin, movePlayed);

                    CurrentGame.Add(Moves[moveIndex]);
                    chanceBlancs = engine.PlayAndEvaluate(Moves[moveIndex].San);

                    chanceToWin = (decimal)(moveIndex % 2 == 0 ? 100 - chanceBlancs : chanceBlancs);



                    movePositions.Add(movePosition.getMovePositionFromDTO(moveInfoDTO));

                }
            }
            return movePositions;
        }




















    }
}
