using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using YourProject.Models;

namespace ConsoleApp13
{
    public static class utils
    {


        private static (int, int) _HandleTimeyCountOfMoveFomr(string TimeControl)
        {
            //40 / 600:0 + 1
            string[] tc = new string[4];
            (int, int) timeControl;
            tc = TimeControl.Split('/', ':', '+');
            // ["40", "600", "0", "1"]
            timeControl.Item1 = int.Parse(tc[1]);
            timeControl.Item2 = int.Parse(tc[2]);

            return timeControl;
        }

        private static (int, int) _HandleTimeControlStadarForm(string TimeControl)
        {
            (int, int) timeControl;
            string[] tc = new string[2];
            tc = TimeControl.Split("+");

            timeControl.Item1 = int.Parse(tc[0]);
            timeControl.Item2 = int.Parse(tc[1]);


            return timeControl;

        }


        private static List<int> _potentielOriginalTime = new List<int>
        {
            180 ,
            300 ,
            600 ,
            1800 ,
            3600 ,
            4500 ,
            7200
        };
        private static Dictionary<int, int> _originalIncrementalTime = new Dictionary<int, int>()
        { 
            { 600 ,  3  } ,
            { 180 , 2 } ,
            {300 , 3 } ,
            {  1800 , 5 } , 
            {  3600 , 10 } , 
           {  4500 , 7 } , 
            { 7200 , 30}
        }; 

        private static int _CurrentGameId = 1;
        public static List<string> getPlayersName()
        {
            string[] st =    new string[]
            {
                "Gukesh D",
                "Sindarov, Javokhir"
            }; 
            return new List<string> { st[0], st[1] };
        }

        public static int getpotentielTime(int time)
        {
            List<int> dif = new List<int>(_potentielOriginalTime.Count);

            for (int index = 0; index < _potentielOriginalTime.Count; index++)
            {
                dif.Add(Math.Abs(_potentielOriginalTime[index] - time));
            }

            int minIndex = dif.IndexOf(dif.Min());
            return _potentielOriginalTime[minIndex];

        }


        public static int  getTimeFromTimeControl(string TimeControl)
        {
            int time = 0; 
            string [] tc = new string[3];
            tc = TimeControl.Split(":");
            time += int.Parse(tc[0]) * 3600;
            time += int.Parse(tc[1]) * 60;
            time += int.Parse(tc[2]);
            return time;
        }


        public static int getTimeFromTimeControl(TimeSpan TimeControl)
        {
            int time = 0;
            time += TimeControl.Hours * 3600;
            time += TimeControl.Minutes * 60;
            time += TimeControl.Seconds; 
            return time;
        }


        public static string getGameInStringFormat(List<MoveInfo> moveInfos)
        {
            string strGame = "";
            if(moveInfos == null) return strGame;
            foreach (var move in moveInfos)
            {
                strGame += move.San;
                strGame += " "; 
            }
            return strGame;
        }


        
        public static int getLogicalIncrementalTime(int originalClock)
        {
            return _originalIncrementalTime[originalClock]; 
        }








        public static string getGameId()
        {

            return  _CurrentGameId++.ToString().PadLeft(5,'0') ;  
        }


        public static void _refreshCurrentGameId()
        {
            _CurrentGameId = 1;
        }



        public static int getValueFromBool(Boolean bl)
        {
            return bl ? 1 : 0;
        }
        public static (int,int) getTimeControl(string TimeControl)
        {

            //This Function Will Return The Time Control Of The Game 
            //first Item is wheter The Full Time in ms
            //The Second is the increment of each move in ms 

            //40/600:0+1
            //180+1

            (int, int) timeControl;
            Regex ByCountOfMovePatternRx = new Regex("^\\d+/\\d+:\\d+\\+\\d+$");
            Regex TimeControlPatternRx = new Regex("^\\d+\\+\\d+$"); 


            if(ByCountOfMovePatternRx.Match(TimeControl).Success)
            {
                return _HandleTimeyCountOfMoveFomr(TimeControl);
            }
            else if (TimeControlPatternRx.Match(TimeControl).Success)
            {
                return _HandleTimeControlStadarForm(TimeControl);
            }
            else
            {
                //We Will Log The Exception To A file
            }


            return (-1, -1);  
        }














        public static int getLongetPotentielTime(int timeTaked)
        {
            List<int> dif = new List<int>(_potentielOriginalTime.Count);

            for (int index = 0; index < _potentielOriginalTime.Count; index++)
            {
                dif.Add(Math.Abs(_potentielOriginalTime[index] - timeTaked));
            }

            int minIndex = dif.IndexOf(dif.Max());
            return _potentielOriginalTime[minIndex];

        }
    }
}
