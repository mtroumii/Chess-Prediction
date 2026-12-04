using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    public static  class Extractor
    {
        public static void ExtractData(string playerBaseName )
        {
            switch(playerBaseName)
            {
                case "Gukesh D":
                    var gukeshGames = PgnImporter._ImportGukeshGames();
                    MovePosition.OpenCsv(playerBaseName);
                    try
                    {
                        foreach (var pgnGame in gukeshGames)
                        {
                            var game = pgnGame.GetMovePositions("Gukesh D");
                            game.ForEach(mp => mp.Save(playerBaseName));
                        }
                    }
                    finally
                    {
                        MovePosition.CloseCsv(playerBaseName);   // fermé même en cas d'exception
                    }
                    break; 

                case "Sindarov, Javokhir":
                    var SindarovGame = PgnImporter._ImportSindarovGames();
                    MovePosition.OpenCsv(playerBaseName);
                    try
                    {
                        foreach (var pgnGame in SindarovGame)
                        {
                            var game = pgnGame.GetMovePositions("Sindarov, Javokhir");
                            game.ForEach(mp => mp.Save(playerBaseName));
                        }
                    }
                    finally
                    {
                        MovePosition.CloseCsv(playerBaseName);   // fermé même en cas d'exception
                    }
                    break;


            }
        }
    }
}
