using ConsoleApp13;
using ConsoleApp13.cleanedData;
using ConsoleApp13.Models;
using System.Data;
using System.Globalization;
using System.Net.Http.Headers;
using System.Runtime.Intrinsics.Arm;
using System.Text.RegularExpressions;
using YourProject.Models;


string path = Path.Combine(
    AppDomain.CurrentDomain.BaseDirectory,
    "master_games.pgn"
);



////List<PgnGame> games = PgnImporter._ImportGames().ToList(); 
////Console.WriteLine($"{games.Count} parties");

//// 1. Résultats
////foreach (var g in games.GroupBy(g => g.Result))
////{
////    Console.WriteLine($"{g.Key} : {g.Count()}");
////}
////foreach(var game in games)
////{
////    Console.WriteLine(game.Moves[0].San);
////}


////PgnGame game1 = games[88];


////Console.WriteLine(game1.White);
////Console.WriteLine(game1.Black); 
////foreach(var move in game1.Moves)
////{
////    Console.WriteLine($"{move.San}   {move.TimeSpent} ");
////Console.WriteLine("-----------------------------------------------------");
////}





////var  sanLaPlusJoue = games
////    .GroupBy(g => g.Moves[0].San.ToString())
////    .Select(g => new
////    {
////        san = g.Key,
////        count = g.Count()

////    })
////    .OrderByDescending(elm => elm.count)
////    .ToList();


////foreach (var move in sanLaPlusJoue)
////{
////    Console.WriteLine($"Le Coup Le Plus Joue : {move.san}   " +
////        $"Number Of Time Played : {move.count} "
////        );
////}


////var averageNumber = games
////    .Average(g => g.Moves.Count);
////Console.WriteLine($"The Average Number Of Move is   : {averageNumber/2}");


////var NumberOfTimeSindarovWin = games
////    .Where(g => (g.White == "Sindarov, Javokhir" && g.Result =="1-0") || (g.Black == "Sindarov, Javokhir" && g.Result == "0-1"))
////    .Count();

////var NumberOfTimeSindarovDraw = games
////    .Where(g => (g.White == "Sindarov, Javokhir" && g.Result == "1/2-1/2") || (g.Black == "Sindarov, Javokhir" && g.Result == "1/2-1/2"))
////    .Count();



////var NumberOfTimeSindarovLost  = games
////    .Where(g => (g.White == "Sindarov, Javokhir" && g.Result == "0-1") || (g.Black == "Sindarov, Javokhir" && g.Result == "1-0"))
////    .Count();


////var TheLonestMove = games
////    .Max(g => g.Moves.Max(m => m.TimeSpent));



////var gameThatOccuredTheLongestMove = games
////    .Where(g => g.Moves.Max(m => m.TimeSpent) == TheLonestMove)
////    .FirstOrDefault();



////var OuvertureWithBigWinPotentiel = games
////    .GroupBy(g => g.Moves[0].San.ToString())
////    .Select(g => new
////    {
////        san = g.Key,
////        count = g.Count() ,
////        winnedCount = g.Count(i => i.Result =="1-0") ,
////        losedCount = g.Count(i => i.Result == "0-1"), 
////        drawCount = g.Count(i => i.Result =="1/2-1/2") ,


////    })
////    .OrderByDescending(elm => elm.count)
////    .ToList();




//////foreach(var game in OuvertureWithBigWinPotentiel)
//////{
//////    decimal percentageToWin = Math.Round(
//////     (decimal)game.winnedCount / game.count,
//////     2
////// );

//////    decimal percentageToLose = Math.Round(
//////     (decimal)game.losedCount / game.count,
//////     2
////// );
//////    decimal percentageTodraw = Math.Round(
//////      (decimal)game.drawCount / game.count,
//////      2
//////  );


//////    Console.WriteLine($"san  : {game.san}   " +
//////        $"potentiel Win Count : {percentageToWin*100}  " +
//////        $"potentiel Lose Count : {percentageToLose*100}   " +
//////        $"potentiel Draw Count : {percentageTodraw*100}"); 
//////}


////var oppenningThatBlackEviteToPlay = games
////    .GroupBy(g => g.Moves[1].San.ToString())
////    .Select(g => new
////    {
////        san = g.Key,
////        count = g.Count()

////    })
////    .OrderBy(elm => elm.count); 

////foreach(var opp in oppenningThatBlackEviteToPlay)
////{
////    Console.WriteLine($"Oppenening  :{opp.san}    Count : {opp.count}");
////}



////var favoriteResponseAgainstE4 = games
////    .Where(g => g.Moves[0].San.ToString() == "e4")
////    .GroupBy(g => g.Moves[1].San.ToString())
////    .Select(g => new
////    {
////        san = g.Key,
////        count = g.Count()
////    })
////    .OrderBy(g => g.count); 


////foreach(var  f in favoriteResponseAgainstE4)
////{
////    Console.WriteLine($"Move  {f.san}    CountOfTime  {f.count}");
////}








////var gukeshWithWhiteAndLose = games
////    .Where(g => g.White == "Gukesh D" && g.Result == "0-1")
////    .Count();

////Console.WriteLine($"The Number Of Time Gukesh Played With The White Piece And He Lose : {gukeshWithWhiteAndLose}");





////var gukeshWithWhiteAndWin = games
////    .Where(g => g.White == "Gukesh D" && g.Result == "1-0")
////    .Count();



////Console.WriteLine($"The Number Of Time Gukesh Played With The White Piece And He Win   : {gukeshWithWhiteAndWin}");




////var gukeshWithWhitendDraw = games
////   .Where(g => g.White == "Gukesh D" && g.Result == "1/2-1/2")
////    .Count();


////Console.WriteLine($"The Number Of Time Gukesh Played With The White Piece And He Draw   : {gukeshWithWhitendDraw}");


////var OrderByTimeControl = games
////    .OrderBy(g => g.timeControl.Item1);

////foreach(var f in OrderByTimeControl)
////{
////    Console.WriteLine($"time Control   :     {f.timeControl.Item1}   " +
////        $" Increment :   {f.timeControl.Item2}   " +
////        $"White Clock  : {f.WhiteClock}   " +
////        $"Black Clock : {f.BlackClock}");
////}


////var GameThatFinishInTimeTrouble = games
////    .Where(g => g.BlackClock == 0 || g.WhiteClock == 0)
////   .Count();


////Console.WriteLine($"The Amount Of Game That Finished In Time Toubel : {GameThatFinishInTimeTrouble}");


////for(int i = 0; i < game1.Moves.Count(); i++)
////{
////    if (i % 2 == 0)
////    {
////        Console.WriteLine($"Clcok After : {game1.Moves[i].ClockAfter}   " +
////            $"  Time Spent : {game1.Moves[i].TimeSpent}");
////    }
////}


////var gukeshGames = PgnImporter._ImportGukeshGames();



////var pgnGame = gukeshGames.First() ;

////var game = pgnGame.GetMovePositions("Gukesh D");

////var secondMove = game[3];
////secondMove.Save();
////var gukeshGames = PgnImporter._ImportGukeshGames();
////var GukeshpgnGame = gukeshGames.First();



////MovePosition.OpenCsv();
////try
////{
////    foreach (var pgnGame in gukeshGames)
////    {
////        var game = pgnGame.GetMovePositions("Gukesh D");
////        game.ForEach(mp => mp.Save());
////    }
////}
////finally
////{
////    MovePosition.CloseCsv();   // fermé même en cas d'exception
////}


////var SindarovGame = PgnImporter._ImportSindarovGames();
////MovePosition.OpenCsv();
////try
////{
////    foreach (var pgnGame in gukeshGames)
////    {
////        var game = pgnGame.GetMovePositions("Sindarov, Javokhir");
////        game.ForEach(mp => mp.Save());
////    }
////}
////finally
////{
////    MovePosition.CloseCsv();   // fermé même en cas d'exception
////}

////using (var engine = new ChessEngine(@"C:\stockfish\stockfish.exe", depth: 15))
////{
////    string pgn =  "e4 e5  Bc4 Nc6  Qf3  d6";

////    // Toute la partie d'un coup :
////    List<double> chances = engine.EvaluateGame(pgn);
////    Console.WriteLine(chances.Max()); 

////    // Ou coup par coup (à brancher dans votre boucle) :
////    engine.NewGame();
////    double chanceBlancs = engine.PlayAndEvaluate("Nf3");
////    double chanceNoirs = 100 - chanceBlancs;


////    Console.WriteLine($"White Chance To Win : {chanceBlancs}");
////    Console.WriteLine($"Black Chance To Win : {chanceNoirs}");
////}


//////Here We Will Extract The Data 
////Extractor.ExtractData("Sindarov, Javokhir");
////Extractor.ExtractData("Gukesh D");




//string _projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..")) ;
//string _csvPath = Path.Combine(_projectRoot, "chessData.csv");

//string _gukeshExtractedPath = Path.Combine(_projectRoot, "extractedData", "gukeshExtractedData.csv");
//string _sindarovExtractedPath = Path.Combine(_projectRoot, "extractedData", "sindarovExtractedData.csv");



//List < RowMove > _SindarovRows = new List<RowMove>();
//foreach (string line in File.ReadAllLines(_sindarovExtractedPath))
//{

//    _SindarovRows.Add(RowMove.Parse(line));
//}



//var CountOfTheGame = _SindarovRows.Count;

//var UnknowenTimeTaked = _SindarovRows
//    .Where(r => r.TimeTaken < 0)
//    .ToList();


////foreach (RowMove row in UnknowenTimeTaked)
////{
////    Console.WriteLine($"Game Id :{row.GameId}  " +
////        $" Original Time :{row.OriginalClockTime}   " +
////        $"Time Taked   :{row.TimeTaken}");
////}




//var differentTournament = _SindarovRows
//    .Select(r => r.Tournament)
//    .Distinct();

////Console.WriteLine(differentTournament.Count());
////foreach(var  row in differentTournament)
////{
////    Console.WriteLine(row);
////}

////var TheLongestMoveThatSindarovTakeTheLongest = _SindarovRows
////    .Select(r => Math.Abs(r.TimeTaken))
////    .Max();


////foreach(var moves in _SindarovRows)
////{
////    Console.WriteLine($"original Time  : {moves.OriginalClockTime}   " +
////        $"Time Taked :{moves.TimeTaken}");
////}


//var originalTime = _SindarovRows
//    .GroupBy(r => r.OriginalClockTime)
//    .Select(m => new
//    {
//        m.Key,
//        Count = m.Count(),
//        Tournament = m.Select(s => s.Tournament),
//        gameId = m.Select(s => s.GameId)
//    });


////foreach (var row in originalTime)

////{
////    Console.WriteLine("-------------------------------------------");
////    Console.WriteLine($"original time : {row.Key}    " +
////        $"Count Of the Move   : {row.Count}   ");
////    Console.WriteLine("Tournament Where Played In  : ");
////    foreach (var trnm in row.Tournament.Distinct())
////    {
////        Console.WriteLine(trnm);
////    }
////    Console.WriteLine($"Game Id     ");
////    foreach (var gameId in row.gameId.Distinct())
////    {

////        Console.WriteLine(gameId);
////    }

////}





//    var gameIdWithPotentieloriginalTime = _SindarovRows
//        .GroupBy(r => r.GameId)
//        .Select(r => new
//        {
//            gameId = r.Key,
//            potentielGameTime = r.Select(t => Math.Abs(  t.TimeTaken)).Sum() - r.Count() * r.Select(t => t.IncrementalTime).First(),
//            originalTime = _SindarovRows.Select(t => t.OriginalClockTime).First()
//        });

//    //foreach (var games in gameIdWithPotentieloriginalTime)
//    //{
//    //    Console.WriteLine($"game iD : {games.gameId}   " +
//    //        $"potentielGameTime   : {games.potentielGameTime}   " +
//    //        $" originalTime    : {games.originalTime}   " +
//    //        $"The Calculating Time : {utils.getpotentielTime(games.potentielGameTime)}");

//    //}




//var UnknownTimeTakenCount = _SindarovRows
//.Where(r =>   Math.Abs(r.TimeTaken)   >=  Math.Abs(r.OriginalClockTime)) 
//.Count();


////Console.WriteLine($"The Count Of Unknown Time Takne  : {UnknownTimeTakenCount} )");




//var UnkownTimeTaked = _SindarovRows
//    .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) || r.TimeTaken < 0   )
//    .GroupBy(r => r.TimeTaken)
//    .Select(g => new
//    {
//        g.Key,
//        Count = g.Count(),
//        gameIds = g.Select(t => t.GameId)
//    });  






////foreach(var  mv in UnkownTimeTaked)
////{
////    Console.WriteLine("-----------------------------------------");
////    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
////    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
////    Console.WriteLine("------------");
////    foreach (var item in mv.gameIds)
////    {
////        Console.WriteLine(item);
////    }
////}


//var gameIdWithPotentielOriginalTime = _SindarovRows
//    .GroupBy(r => r.GameId)
//    .ToDictionary(
//        g => g.Key,
//        g => new
//        {
//            PotentielGameTime = g.Sum(t => Math.Abs(t.TimeTaken)) - g.Count() * g.First().IncrementalTime,
//            OriginalTime = g.First().OriginalClockTime
//        });




// _SindarovRows.ForEach(r => r.OriginalClockTime =  utils.getpotentielTime( gameIdWithPotentielOriginalTime[r.GameId].PotentielGameTime)) ;


//var afterCleanning = _SindarovRows
//    .GroupBy(r => r.OriginalClockTime)
//    .Select(t => new
//    {
//        originalTime =   t.Key   ,
//        Count = t.Count() 

//    });




////foreach(var clRow in afterCleanning)
////{
////    Console.WriteLine("--------------------------");
////    Console.WriteLine($"The Original Time   :{clRow.originalTime}   " +
////        $" The Count of The Game : {clRow.Count}");
////}







//var AfterUnkownTimeTaked = _SindarovRows
//    .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) /*|| r.TimeTaken < 0*/)
//    .GroupBy(r => r.TimeTaken)
//    .ToDictionary(g =>
//       g.Key,
//       g => new
//       {
//           gameIds = g.Select(t => t.GameId),
//       }


//    );
////.Select(g => new
////{
////    g.Key,
////    Count = g.Count(),
////    gameInfo = g.Select(t => new
////    {
////        t.GameId , 
////        t.OriginalClockTime
////    })
////});







////foreach( var  (timeTaked , Info) in AfterUnkownTimeTaked)
////{
////    Console.WriteLine($"Time Taked  :{timeTaked}   ");
////    foreach( var info in Info.gameIds)
////    {
////        Console.WriteLine(info);
////    }
////}











//string PlayerName = "Sindarov, Javokhir";
//Extractor.ExtractData(PlayerName);
//PlayerName = "Gukesh D";
//Extractor.ExtractData(PlayerName);






////foreach (var mv in AfterUnkownTimeTaked)
////{
////    Console.WriteLine("-----------------------------------------");
////    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
////    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
////    Console.WriteLine("------------");
////    foreach (var item in mv.gameInfo)
////    {
////        Console.WriteLine($"Game Id  :{item.GameId}    " +
////            $"the otiginalTime Of This Game :{item.OriginalClockTime}");
////    }
////}



//Dictionary<string,List<int> > PregameIdoriginalTimeBasedOnTimeTaked = new Dictionary<string,List<int>>();
//foreach (var (timeTaked, info) in AfterUnkownTimeTaked)

//{
//    foreach (var gameId in info.gameIds)
//    {
//        if (PregameIdoriginalTimeBasedOnTimeTaked.ContainsKey(gameId))
//            PregameIdoriginalTimeBasedOnTimeTaked[gameId].Add(timeTaked);
//        else
//        {
//            List<int> times = new List<int>();
//            times.Add(timeTaked);  ; 
//            PregameIdoriginalTimeBasedOnTimeTaked.Add(gameId, times);
//        }
//    }
//}




//Dictionary<string, int> gameIdTimeTaked = PregameIdoriginalTimeBasedOnTimeTaked
//    .ToDictionary(g =>
//       g.Key,
//       g => g.Value.Max()

//        );



//foreach (var (gameId, timeTaken) in gameIdTimeTaked)
//{
//    Console.WriteLine($"Game Id :{gameId}     " +
//        $"Time Taken  :{timeTaken}");
//}













//var vlAfterUnkownTimeTaked = _SindarovRows
//    .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) /*|| r.TimeTaken < 0*/)
//    .GroupBy(r => r.TimeTaken)
////.ToDictionary(g =>
////   g.Key,
////   g => new
////   {
////       gameIds = g.Select(t => t.GameId),
////   }


////);
//.Select(g => new
//{
//    g.Key,
//    Count = g.Count(),
//    gameInfo = g.Select(t => new
//    {
//        t.GameId,
//        t.OriginalClockTime
//    })
//});



////foreach (var mv in vlAfterUnkownTimeTaked)
////{
////    Console.WriteLine("-----------------------------------------");
////    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
////    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
////    Console.WriteLine("------------");
////    foreach (var item in mv.gameInfo)
////    {
////        Console.WriteLine($"Game Id  :{item.GameId}    " +
////            $"the otiginalTime Of This Game :{item.OriginalClockTime}");
////    }
////}





//foreach (var rowMove in _SindarovRows)
//{
//     if( gameIdTimeTaked.ContainsKey(rowMove.GameId))
//     {
//        rowMove.OriginalClockTime = utils.getLongetPotentielTime(gameIdTimeTaked[rowMove.GameId]);
//     }
//}








////foreach(var  rowMove in _SindarovRows)
////{

////        Console.WriteLine($"Game Id : {rowMove.GameId}   " +
////        $"Original  Time Clock  : {rowMove.OriginalClockTime}");


////}



//// We Take That The Two Symetrical Column hasInClock  And opponentHasInClock That Not Contain big outlier 
////So every -1 value will be 0 value 




////This Variable is So essentiel , Ans Take Me To decide Wheter I Can Do With Time Taken
//var aboutTimeTaked = _SindarovRows
//    .Where(r => r.TimeTaken < 0)
//    .GroupBy(r => r.TimeTaken)
//    .Select(g => new
//    {
//        timeTaked =  g.Key , 
//        Count  = g.Count() , 
//        GameOriginalTime = g.Select( t=> t.OriginalClockTime) 
//    }
//     );



////foreach (var TimeTaked in aboutTimeTaked)
////{
////    Console.WriteLine("========================================");
////    Console.WriteLine($"Time Taked : {TimeTaked.timeTaked}    " +
////        $" The Count Of The Moves : {TimeTaked.Count}");
////    Console.WriteLine("------------------------------");
////    foreach (var item in TimeTaked.GameOriginalTime)
////    {
////        Console.WriteLine($"the Original Time  : {item}");
////    }
////}





////And Here Is The Decision : 
//foreach(var row in _SindarovRows)
//{
//    if (row.TimeTaken < 0) row.TimeTaken = Math.Abs(row.TimeTaken);
//}





//var aboutTimeTaked1 = _SindarovRows
//    .Where(r => r.TimeTaken < 0)
//    .GroupBy(r => r.TimeTaken)
//    .Select(g => new
//    {
//        timeTaked = g.Key,
//        Count = g.Count(),
//        GameOriginalTime = g.Select(t => t.OriginalClockTime)
//    }
//     );



//foreach (var TimeTaked in aboutTimeTaked1)
//{
//    Console.WriteLine("========================================");
//    Console.WriteLine($"Time Taked : {TimeTaked.timeTaked}    " +
//        $" The Count Of The Moves : {TimeTaked.Count}");
//    Console.WriteLine("------------------------------");
//    foreach (var item in TimeTaked.GameOriginalTime)
//    {
//        Console.WriteLine($"the Original Time  : {item}");
//    }
//}





//dataCleaner dc = new dataCleaner();

//dc.CleanSindarovData();
//dc.ParseSindarovCleanedData(); 
////var aboutIncrementalTime = dataCleaner._SindarovRows
////    .GroupBy(r => r.IncrementalTime)
////    .Select(r => new
////    {
////        IncrementalTime = r.Key,
////        CountOfTheGame = r.Count() , 
////        Game = r.Select(s => s.OriginalClockTime).Take(100)
////    });



////foreach(var about in aboutIncrementalTime)
////{
////    Console.WriteLine("====================================");
////    Console.WriteLine($"Incremental Time   :   {about.IncrementalTime}    " +
////        $"Count Of The Game :{about.CountOfTheGame}");
////    Console.WriteLine("------------------------------------------");
////    foreach(var e in  about.Game)
////    {
////        Console.WriteLine($"Original Time : {e} ");
////    }
////}




//foreach(var e in dataCleaner._SindarovRows)
//{
//    if(e.IncrementalTime < 0  || e.IncrementalTime > 60)
//    {
//        e.IncrementalTime = utils.getLogicalIncrementalTime(e.OriginalClockTime) ;
//    }
//}





//var aboutIncrementalTime = dataCleaner._SindarovRows
//    .GroupBy(r => r.IncrementalTime)
//    .Select(r => new
//    {
//        IncrementalTime = r.Key,
//        CountOfTheGame = r.Count(),
//        Game = r.Select(s => s.OriginalClockTime).Take(100)
//    });



//foreach (var about in aboutIncrementalTime)
//{
//    Console.WriteLine("====================================");
//    Console.WriteLine($"Incremental Time   :   {about.IncrementalTime}    " +
//        $"Count Of The Game :{about.CountOfTheGame}");
//    Console.WriteLine("------------------------------------------");
//    foreach (var e in about.Game)
//    {
//        Console.WriteLine($"Original Time : {e} ");
//    }
//}














var SindarovRow = dataCleaner._SindarovRows;
var DifferentTournment = SindarovRow
 .Select(r => r.Tournament)
 .Distinct();



//foreach (var row in DifferentTournment)
//{
//    Console.WriteLine(row);
//}

dataCleaner dc = new dataCleaner();
dc.LoadSindarovRows();
dc.CleanSindarovData();
dc.ParseSindarovCleanedData();

string modelPath = @"C:\Users\troum\source\repos\ChessPrediction\ChessPrediction\Models\SindarovModel.zip";

// Entraîner (à faire une fois)
ModelTrainer.TrainSindarovModel(modelPath);


Console.WriteLine("Traniner Has Finihsed Let's Predict ");
// Prédire
var predictor = new MovePredictor(modelPath);

var situation = new MoveData
{
    GameId = "",
    IsWhite = true,
    IsBlack = false,
    Elo = 2750,
    OpponentElo = 2700,
    CurrentGame = "e2e4 e7e5 g1f3",
    IsWhiteTour = true,
    IsBlackTour = false,
    IsPlayingAgainstSearchedOpponent = false,
    Tournament = "Tata Steel",
    DateOfTournament = "2026-01-15",
    MoveNumber = 3,
    HasInClock = 5400,
    OpponentHasInClock = 5400,
    OriginalClockTime = 5400,
    IncrementalTime = 30,
    MovePlayed = ""
};

Console.WriteLine($"Meilleur coup : {predictor.PredictBest(situation)}");
foreach (var (coup, p) in predictor.PredictTop(situation, 3))
    Console.WriteLine($"{coup} : {p:P1}");



