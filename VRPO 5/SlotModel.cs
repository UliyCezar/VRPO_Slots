using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace VRPO_5
{
    internal class SlotModel
    {
        public int Score { get; set; } = 100;
        public int Bet { get; set; } = 1;
        
        public int Result1;
        public int Result2;
        public int Result3;

        Random random = new Random();

        public int GetRandomIndex(int index)
        {
            return random.Next(index);
        }

        public int winType()
        {
            if (Result1 == Result2 && Result2 == Result3)
            {
                return 5;
            }
            if (Result1 == Result2 ||  Result1 == Result3 || Result2 == Result3)
            {
                return 2;
            }
            return 0;
        }

        public int CalculateWin()
        {
            return Bet * winType();
        }
    }
}
