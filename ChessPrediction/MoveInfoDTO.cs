using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YourProject.Models;

namespace ConsoleApp13
{
    public  class MoveInfoDTO
    {
        public int TimeTaked { get; set; }
        public string movePlayed { get; set; }
        public int hasInClock { get; set; }
        public int opponentHasInClock { get; set; }
        public List<MoveInfo> moveInfos { get; set;  }
        public decimal chanceToWin { get; set; }


        public MoveInfoDTO(int timeTaked  ,  List<MoveInfo> moveInfos , int hasInClock ,int  opponentHasInClock , 
            decimal chanceToWin , string movePlayed)
        {
            this.chanceToWin = chanceToWin;
            this.hasInClock = hasInClock; 
            this.moveInfos = new List<MoveInfo>(moveInfos) ;
            this.TimeTaked= timeTaked;
            this.movePlayed = movePlayed;
            this.opponentHasInClock = opponentHasInClock;

        }


    }
}
