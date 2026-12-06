using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13.cleanedData
{
    public   class dataCleaner
    {
        public static readonly string _GukeshCleanedFileName = "gukeshCleanedData.csv";
        public static readonly string _SindarovCleanedFileName = "sindarovCleanedData.csv";
        public static readonly string projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
        public static readonly  string DirectGukeshcleanedData = Path.Combine(projectRoot, "cleanedData", _GukeshCleanedFileName);
        public static readonly string DirectSindarovcleanedData = Path.Combine(projectRoot, "cleanedData", _SindarovCleanedFileName);

      
        public static List<RowMove> _GukeshRows = new List<RowMove>();
        public static List<RowMove> _SindarovRows = new List<RowMove>();


        public dataCleaner()
        {
            _GukeshRows = new List<RowMove>(LoadGukeshRows());
            _SindarovRows = new List<RowMove>(LoadSindarovRows()); 
        }

       

        public   List<RowMove> LoadGukeshRows()
        {
            string _projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            string _csvPath = Path.Combine(_projectRoot, "chessData.csv");

            string _gukeshExtractedPath = Path.Combine(_projectRoot, "extractedData", "gukeshExtractedData.csv");
            string _sindarovExtractedPath = Path.Combine(_projectRoot, "extractedData", "sindarovExtractedData.csv");



            List<RowMove> rows = new List<RowMove>();
            foreach (string line in File.ReadAllLines(_gukeshExtractedPath))
            {

                rows.Add(RowMove.Parse(line));
            }
            return rows;
        }
        public  List<RowMove> LoadSindarovRows()
        {
            string _projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", ".."));
            string _csvPath = Path.Combine(_projectRoot, "chessData.csv");

            string _gukeshExtractedPath = Path.Combine(_projectRoot, "extractedData", "gukeshExtractedData.csv");
            string _sindarovExtractedPath = Path.Combine(_projectRoot, "extractedData", "sindarovExtractedData.csv");



            List<RowMove> rows = new List<RowMove>();
            foreach (string line in File.ReadAllLines(_sindarovExtractedPath))
            {

                rows.Add(RowMove.Parse(line));
            }
            return rows;
        }



        public void CleanSindarovData()
        {
            var rows = _SindarovRows;

            var CountOfTheGame = rows.Count;

            var UnknowenTimeTaked = rows
                .Where(r => r.TimeTaken < 0)
                .ToList();


            //foreach (RowMove row in UnknowenTimeTaked)
            //{
            //    Console.WriteLine($"Game Id :{row.GameId}  " +
            //        $" Original Time :{row.OriginalClockTime}   " +
            //        $"Time Taked   :{row.TimeTaken}");
            //}




            var differentTournament = rows
                .Select(r => r.Tournament)
                .Distinct();

            //Console.WriteLine(differentTournament.Count());
            //foreach(var  row in differentTournament)
            //{
            //    Console.WriteLine(row);
            //}

            //var TheLongestMoveThatSindarovTakeTheLongest = rows
            //    .Select(r => Math.Abs(r.TimeTaken))
            //    .Max();


            //foreach(var moves in rows)
            //{
            //    Console.WriteLine($"original Time  : {moves.OriginalClockTime}   " +
            //        $"Time Taked :{moves.TimeTaken}");
            //}


            var originalTime = rows
                .GroupBy(r => r.OriginalClockTime)
                .Select(m => new
                {
                    m.Key,
                    Count = m.Count(),
                    Tournament = m.Select(s => s.Tournament),
                    gameId = m.Select(s => s.GameId)
                });


            //foreach (var row in originalTime)

            //{
            //    Console.WriteLine("-------------------------------------------");
            //    Console.WriteLine($"original time : {row.Key}    " +
            //        $"Count Of the Move   : {row.Count}   ");
            //    Console.WriteLine("Tournament Where Played In  : ");
            //    foreach (var trnm in row.Tournament.Distinct())
            //    {
            //        Console.WriteLine(trnm);
            //    }
            //    Console.WriteLine($"Game Id     ");
            //    foreach (var gameId in row.gameId.Distinct())
            //    {

            //        Console.WriteLine(gameId);
            //    }

            //}





            var gameIdWithPotentieloriginalTime = rows
                .GroupBy(r => r.GameId)
                .Select(r => new
                {
                    gameId = r.Key,
                    potentielGameTime = r.Select(t => Math.Abs(t.TimeTaken)).Sum() - r.Count() * r.Select(t => t.IncrementalTime).First(),
                    originalTime = rows.Select(t => t.OriginalClockTime).First()
                });

            //foreach (var games in gameIdWithPotentieloriginalTime)
            //{
            //    Console.WriteLine($"game iD : {games.gameId}   " +
            //        $"potentielGameTime   : {games.potentielGameTime}   " +
            //        $" originalTime    : {games.originalTime}   " +
            //        $"The Calculating Time : {utils.getpotentielTime(games.potentielGameTime)}");

            //}




            var UnknownTimeTakenCount = rows
            .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime))
            .Count();


            //Console.WriteLine($"The Count Of Unknown Time Takne  : {UnknownTimeTakenCount} )");




            var UnkownTimeTaked = rows
                .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) || r.TimeTaken < 0)
                .GroupBy(r => r.TimeTaken)
                .Select(g => new
                {
                    g.Key,
                    Count = g.Count(),
                    gameIds = g.Select(t => t.GameId)
                });






            //foreach(var  mv in UnkownTimeTaked)
            //{
            //    Console.WriteLine("-----------------------------------------");
            //    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
            //    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
            //    Console.WriteLine("------------");
            //    foreach (var item in mv.gameIds)
            //    {
            //        Console.WriteLine(item);
            //    }
            //}


            var gameIdWithPotentielOriginalTime = rows
                .GroupBy(r => r.GameId)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        PotentielGameTime = g.Sum(t => Math.Abs(t.TimeTaken)) - g.Count() * g.First().IncrementalTime,
                        OriginalTime = g.First().OriginalClockTime
                    });




            rows.ForEach(r => r.OriginalClockTime = utils.getpotentielTime(gameIdWithPotentielOriginalTime[r.GameId].PotentielGameTime));


            var afterCleanning = rows
                .GroupBy(r => r.OriginalClockTime)
                .Select(t => new
                {
                    originalTime = t.Key,
                    Count = t.Count()

                });




            //foreach(var clRow in afterCleanning)
            //{
            //    Console.WriteLine("--------------------------");
            //    Console.WriteLine($"The Original Time   :{clRow.originalTime}   " +
            //        $" The Count of The Game : {clRow.Count}");
            //}







            var AfterUnkownTimeTaked = rows
                .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) /*|| r.TimeTaken < 0*/)
                .GroupBy(r => r.TimeTaken)
                .ToDictionary(g =>
                   g.Key,
                   g => new
                   {
                       gameIds = g.Select(t => t.GameId),
                   }


                );
            //.Select(g => new
            //{
            //    g.Key,
            //    Count = g.Count(),
            //    gameInfo = g.Select(t => new
            //    {
            //        t.GameId , 
            //        t.OriginalClockTime
            //    })
            //});







            //foreach( var  (timeTaked , Info) in AfterUnkownTimeTaked)
            //{
            //    Console.WriteLine($"Time Taked  :{timeTaked}   ");
            //    foreach( var info in Info.gameIds)
            //    {
            //        Console.WriteLine(info);
            //    }
            //}



















            //foreach (var mv in AfterUnkownTimeTaked)
            //{
            //    Console.WriteLine("-----------------------------------------");
            //    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
            //    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
            //    Console.WriteLine("------------");
            //    foreach (var item in mv.gameInfo)
            //    {
            //        Console.WriteLine($"Game Id  :{item.GameId}    " +
            //            $"the otiginalTime Of This Game :{item.OriginalClockTime}");
            //    }
            //}



            Dictionary<string, List<int>> PregameIdoriginalTimeBasedOnTimeTaked = new Dictionary<string, List<int>>();

            foreach (var (timeTaked, info) in AfterUnkownTimeTaked)
            {
                foreach (var gameId in info.gameIds)
                {
                    if (PregameIdoriginalTimeBasedOnTimeTaked.ContainsKey(gameId))
                        PregameIdoriginalTimeBasedOnTimeTaked[gameId].Add(timeTaked);
                    else
                    {
                        List<int> times = new List<int>();
                        times.Add(timeTaked); ;
                        PregameIdoriginalTimeBasedOnTimeTaked.Add(gameId, times);
                    }
                }
            }




            Dictionary<string, int> gameIdTimeTaked = PregameIdoriginalTimeBasedOnTimeTaked
                .ToDictionary(g =>
                   g.Key,
                   g => g.Value.Max()

                    );



            //foreach (var (gameId, timeTaken) in gameIdTimeTaked)
            //{
            //    Console.WriteLine($"Game Id :{gameId}     " +
            //        $"Time Taken  :{timeTaken}");
            //}













            var vlAfterUnkownTimeTaked = rows
                .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) /*|| r.TimeTaken < 0*/)
                .GroupBy(r => r.TimeTaken)
            //.ToDictionary(g =>
            //   g.Key,
            //   g => new
            //   {
            //       gameIds = g.Select(t => t.GameId),
            //   }


            //);
            .Select(g => new
            {
                g.Key,
                Count = g.Count(),
                gameInfo = g.Select(t => new
                {
                    t.GameId,
                    t.OriginalClockTime
                })
            });



            //foreach (var mv in vlAfterUnkownTimeTaked)
            //{
            //    Console.WriteLine("-----------------------------------------");
            //    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
            //    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
            //    Console.WriteLine("------------");
            //    foreach (var item in mv.gameInfo)
            //    {
            //        Console.WriteLine($"Game Id  :{item.GameId}    " +
            //            $"the otiginalTime Of This Game :{item.OriginalClockTime}");
            //    }
            //}





            foreach (var rowMove in rows)
            {
                if (gameIdTimeTaked.ContainsKey(rowMove.GameId))
                {
                    rowMove.OriginalClockTime = utils.getLongetPotentielTime(gameIdTimeTaked[rowMove.GameId]);
                }
            }








            //foreach(var  rowMove in rows)
            //{

            //        Console.WriteLine($"Game Id : {rowMove.GameId}   " +
            //        $"Original  Time Clock  : {rowMove.OriginalClockTime}");


            //}



            // We Take That The Two Symetrical Column hasInClock  And opponentHasInClock That Not Contain big outlier 
            //So every -1 value will be 0 value 

            foreach (var rowMove in rows)
            {
                if (rowMove.HasInClock < 0)
                {
                    rowMove.HasInClock = Math.Abs(rowMove.HasInClock);
                }
                if (rowMove.OpponentHasInClock < 0)
                {
                    rowMove.OpponentHasInClock = Math.Abs(rowMove.OpponentHasInClock);
                }
            }

            //This Variable is So essentiel , Ans Take Me To decide Wheter I Can Do With Time Taken
            var aboutTimeTaked = rows
                .Where(r => r.TimeTaken < 0)
                .GroupBy(r => r.TimeTaken)
                .Select(g => new
                {
                    timeTaked = g.Key,
                    Count = g.Count(),
                    GameOriginalTime = g.Select(t => t.OriginalClockTime)
                }
                 );



            //foreach (var TimeTaked in aboutTimeTaked)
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





            //And Here Is The Decision : 
            foreach (var row in rows)
            {
                if (row.TimeTaken < 0) row.TimeTaken = Math.Abs(row.TimeTaken);
            }





            var aboutTimeTaked1 = rows
                .Where(r => r.TimeTaken < 0)
                .GroupBy(r => r.TimeTaken)
                .Select(g => new
                {
                    timeTaked = g.Key,
                    Count = g.Count(),
                    GameOriginalTime = g.Select(t => t.OriginalClockTime)
                }
                 );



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


















            //var aboutIncrementalTime = dataCleaner._SindarovRows
            //    .GroupBy(r => r.IncrementalTime)
            //    .Select(r => new
            //    {
            //        IncrementalTime = r.Key,
            //        CountOfTheGame = r.Count() , 
            //        Game = r.Select(s => s.OriginalClockTime).Take(100)
            //    });



            //foreach(var about in aboutIncrementalTime)
            //{
            //    Console.WriteLine("====================================");
            //    Console.WriteLine($"Incremental Time   :   {about.IncrementalTime}    " +
            //        $"Count Of The Game :{about.CountOfTheGame}");
            //    Console.WriteLine("------------------------------------------");
            //    foreach(var e in  about.Game)
            //    {
            //        Console.WriteLine($"Original Time : {e} ");
            //    }
            //}




            foreach (var e in rows)
            {
                if (e.IncrementalTime < 0 || e.IncrementalTime > 60)
                {
                    e.IncrementalTime = utils.getLogicalIncrementalTime(e.OriginalClockTime);
                }
            }





            var aboutIncrementalTime = dataCleaner._SindarovRows
                .GroupBy(r => r.IncrementalTime)
                .Select(r => new
                {
                    IncrementalTime = r.Key,
                    CountOfTheGame = r.Count(),
                    Game = r.Select(s => s.OriginalClockTime).Take(100)
                });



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
        }

        private void CleanGukeshData()
        {
            var rows =     _GukeshRows; 

            var CountOfTheGame = rows.Count;

            var UnknowenTimeTaked = rows
                .Where(r => r.TimeTaken < 0)
                .ToList();


            //foreach (RowMove row in UnknowenTimeTaked)
            //{
            //    Console.WriteLine($"Game Id :{row.GameId}  " +
            //        $" Original Time :{row.OriginalClockTime}   " +
            //        $"Time Taked   :{row.TimeTaken}");
            //}




            var differentTournament = rows
                .Select(r => r.Tournament)
                .Distinct();

            //Console.WriteLine(differentTournament.Count());
            //foreach(var  row in differentTournament)
            //{
            //    Console.WriteLine(row);
            //}

            //var TheLongestMoveThatSindarovTakeTheLongest = rows
            //    .Select(r => Math.Abs(r.TimeTaken))
            //    .Max();


            //foreach(var moves in rows)
            //{
            //    Console.WriteLine($"original Time  : {moves.OriginalClockTime}   " +
            //        $"Time Taked :{moves.TimeTaken}");
            //}


            var originalTime = rows
                .GroupBy(r => r.OriginalClockTime)
                .Select(m => new
                {
                    m.Key,
                    Count = m.Count(),
                    Tournament = m.Select(s => s.Tournament),
                    gameId = m.Select(s => s.GameId)
                });


            //foreach (var row in originalTime)

            //{
            //    Console.WriteLine("-------------------------------------------");
            //    Console.WriteLine($"original time : {row.Key}    " +
            //        $"Count Of the Move   : {row.Count}   ");
            //    Console.WriteLine("Tournament Where Played In  : ");
            //    foreach (var trnm in row.Tournament.Distinct())
            //    {
            //        Console.WriteLine(trnm);
            //    }
            //    Console.WriteLine($"Game Id     ");
            //    foreach (var gameId in row.gameId.Distinct())
            //    {

            //        Console.WriteLine(gameId);
            //    }

            //}





            var gameIdWithPotentieloriginalTime = rows
                .GroupBy(r => r.GameId)
                .Select(r => new
                {
                    gameId = r.Key,
                    potentielGameTime = r.Select(t => Math.Abs(t.TimeTaken)).Sum() - r.Count() * r.Select(t => t.IncrementalTime).First(),
                    originalTime = rows.Select(t => t.OriginalClockTime).First()
                });

            //foreach (var games in gameIdWithPotentieloriginalTime)
            //{
            //    Console.WriteLine($"game iD : {games.gameId}   " +
            //        $"potentielGameTime   : {games.potentielGameTime}   " +
            //        $" originalTime    : {games.originalTime}   " +
            //        $"The Calculating Time : {utils.getpotentielTime(games.potentielGameTime)}");

            //}




            var UnknownTimeTakenCount = rows
            .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime))
            .Count();


            //Console.WriteLine($"The Count Of Unknown Time Takne  : {UnknownTimeTakenCount} )");




            var UnkownTimeTaked = rows
                .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) || r.TimeTaken < 0)
                .GroupBy(r => r.TimeTaken)
                .Select(g => new
                {
                    g.Key,
                    Count = g.Count(),
                    gameIds = g.Select(t => t.GameId)
                });






            //foreach(var  mv in UnkownTimeTaked)
            //{
            //    Console.WriteLine("-----------------------------------------");
            //    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
            //    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
            //    Console.WriteLine("------------");
            //    foreach (var item in mv.gameIds)
            //    {
            //        Console.WriteLine(item);
            //    }
            //}


            var gameIdWithPotentielOriginalTime = rows
                .GroupBy(r => r.GameId)
                .ToDictionary(
                    g => g.Key,
                    g => new
                    {
                        PotentielGameTime = g.Sum(t => Math.Abs(t.TimeTaken)) - g.Count() * g.First().IncrementalTime,
                        OriginalTime = g.First().OriginalClockTime
                    });




            rows.ForEach(r => r.OriginalClockTime = utils.getpotentielTime(gameIdWithPotentielOriginalTime[r.GameId].PotentielGameTime));


            var afterCleanning = rows
                .GroupBy(r => r.OriginalClockTime)
                .Select(t => new
                {
                    originalTime = t.Key,
                    Count = t.Count()

                });




            //foreach(var clRow in afterCleanning)
            //{
            //    Console.WriteLine("--------------------------");
            //    Console.WriteLine($"The Original Time   :{clRow.originalTime}   " +
            //        $" The Count of The Game : {clRow.Count}");
            //}







            var AfterUnkownTimeTaked = rows
                .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) /*|| r.TimeTaken < 0*/)
                .GroupBy(r => r.TimeTaken)
                .ToDictionary(g =>
                   g.Key,
                   g => new
                   {
                       gameIds = g.Select(t => t.GameId),
                   }


                );
            //.Select(g => new
            //{
            //    g.Key,
            //    Count = g.Count(),
            //    gameInfo = g.Select(t => new
            //    {
            //        t.GameId , 
            //        t.OriginalClockTime
            //    })
            //});







            //foreach( var  (timeTaked , Info) in AfterUnkownTimeTaked)
            //{
            //    Console.WriteLine($"Time Taked  :{timeTaked}   ");
            //    foreach( var info in Info.gameIds)
            //    {
            //        Console.WriteLine(info);
            //    }
            //}



















            //foreach (var mv in AfterUnkownTimeTaked)
            //{
            //    Console.WriteLine("-----------------------------------------");
            //    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
            //    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
            //    Console.WriteLine("------------");
            //    foreach (var item in mv.gameInfo)
            //    {
            //        Console.WriteLine($"Game Id  :{item.GameId}    " +
            //            $"the otiginalTime Of This Game :{item.OriginalClockTime}");
            //    }
            //}



            Dictionary<string, List<int>> PregameIdoriginalTimeBasedOnTimeTaked = new Dictionary<string, List<int>>();

            foreach (var (timeTaked, info) in AfterUnkownTimeTaked)
            {
                foreach (var gameId in info.gameIds)
                {
                    if (PregameIdoriginalTimeBasedOnTimeTaked.ContainsKey(gameId))
                        PregameIdoriginalTimeBasedOnTimeTaked[gameId].Add(timeTaked);
                    else
                    {
                        List<int> times = new List<int>();
                        times.Add(timeTaked); ;
                        PregameIdoriginalTimeBasedOnTimeTaked.Add(gameId, times);
                    }
                }
            }




            Dictionary<string, int> gameIdTimeTaked = PregameIdoriginalTimeBasedOnTimeTaked
                .ToDictionary(g =>
                   g.Key,
                   g => g.Value.Max()

                    );



            foreach (var (gameId, timeTaken) in gameIdTimeTaked)
            {
                Console.WriteLine($"Game Id :{gameId}     " +
                    $"Time Taken  :{timeTaken}");
            }













            var vlAfterUnkownTimeTaked = rows
                .Where(r => Math.Abs(r.TimeTaken) >= Math.Abs(r.OriginalClockTime) /*|| r.TimeTaken < 0*/)
                .GroupBy(r => r.TimeTaken)
            //.ToDictionary(g =>
            //   g.Key,
            //   g => new
            //   {
            //       gameIds = g.Select(t => t.GameId),
            //   }


            //);
            .Select(g => new
            {
                g.Key,
                Count = g.Count(),
                gameInfo = g.Select(t => new
                {
                    t.GameId,
                    t.OriginalClockTime
                })
            });



            //foreach (var mv in vlAfterUnkownTimeTaked)
            //{
            //    Console.WriteLine("-----------------------------------------");
            //    Console.WriteLine($"The Unknown Time Taked : {mv.Key}");
            //    Console.WriteLine($"The Count Of The Unknown Time :{mv.Count}");
            //    Console.WriteLine("------------");
            //    foreach (var item in mv.gameInfo)
            //    {
            //        Console.WriteLine($"Game Id  :{item.GameId}    " +
            //            $"the otiginalTime Of This Game :{item.OriginalClockTime}");
            //    }
            //}





            foreach (var rowMove in rows)
            {
                if (gameIdTimeTaked.ContainsKey(rowMove.GameId))
                {
                    rowMove.OriginalClockTime = utils.getLongetPotentielTime(gameIdTimeTaked[rowMove.GameId]);
                }
            }








            //foreach(var  rowMove in rows)
            //{

            //        Console.WriteLine($"Game Id : {rowMove.GameId}   " +
            //        $"Original  Time Clock  : {rowMove.OriginalClockTime}");


            //}



            // We Take That The Two Symetrical Column hasInClock  And opponentHasInClock That Not Contain big outlier 
            //So every -1 value will be 0 value 




            //This Variable is So essentiel , Ans Take Me To decide Wheter I Can Do With Time Taken
            var aboutTimeTaked = rows
                .Where(r => r.TimeTaken < 0)
                .GroupBy(r => r.TimeTaken)
                .Select(g => new
                {
                    timeTaked = g.Key,
                    Count = g.Count(),
                    GameOriginalTime = g.Select(t => t.OriginalClockTime)
                }
                 );



            //foreach (var TimeTaked in aboutTimeTaked)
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





            //And Here Is The Decision : 
            foreach (var row in rows)
            {
                if (row.TimeTaken < 0) row.TimeTaken = Math.Abs(row.TimeTaken);
            }





            var aboutTimeTaked1 = rows
                .Where(r => r.TimeTaken < 0)
                .GroupBy(r => r.TimeTaken)
                .Select(g => new
                {
                    timeTaked = g.Key,
                    Count = g.Count(),
                    GameOriginalTime = g.Select(t => t.OriginalClockTime)
                }
                 );



            foreach (var TimeTaked in aboutTimeTaked1)
            {
                Console.WriteLine("========================================");
                Console.WriteLine($"Time Taked : {TimeTaked.timeTaked}    " +
                    $" The Count Of The Moves : {TimeTaked.Count}");
                Console.WriteLine("------------------------------");
                foreach (var item in TimeTaked.GameOriginalTime)
                {
                    Console.WriteLine($"the Original Time  : {item}");
                }
            }

        }


        private void ParseGukeshCleanedData()
        {

        }


        public void ParseSindarovCleanedData()
        {
            Dictionary<string, List<RowMove>> whiteParts = _SindarovRows
.Where(r => r.IsBlack)
.GroupBy(r => r.GameId)
.ToDictionary(
  g => g.Key,          // clé : GameId
  g => g.ToList());





            Dictionary<string, List<RowMove>> blackParts = _SindarovRows
      .Where(r => r.IsBlack)
      .GroupBy(r => r.GameId)
      .ToDictionary(
          g => g.Key,          // clé : GameId
          g => g.ToList());


            using (StreamWriter writer = new StreamWriter(DirectSindarovcleanedData, true, Encoding.UTF8))
            {
                //foreach (RowMove move in _SindarovRows)
                //{
                //    writer.WriteLine(move.ToRecord());
                //}


                
                foreach(var (gameId , fullGame) in blackParts )
                {
                     for(int i  = 1; i < fullGame.Count; i+=2)
                    {
                        writer.WriteLine(fullGame[i].ToRecord());
                    }
                     break;
                }





                foreach (var (gameId, fullGame) in whiteParts)
                {
                    for (int i = 0; i < fullGame.Count; i += 2)
                    {
                        writer.WriteLine(fullGame[i].ToRecord());
                    }
                    break; 
                }











            }
        }















    }
}
