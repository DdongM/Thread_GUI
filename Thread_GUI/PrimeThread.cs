using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thread_GUI
{
    class PrimeThread
    {
        public string IsPrime;
        public int tmp_val;
        public int ThreadFlag = 0;

        public void PrimeNumberChecker()
        {
            int res = 0;
            int nonPrimeFlag = 0;
            int denominator = 2;
            while (denominator < tmp_val)
            {
                res = tmp_val % denominator;
                if (res == 0)
                {
                    nonPrimeFlag = 1;
                    //break;                    
                }
                denominator++;
            }

            if (nonPrimeFlag == 0) IsPrime="Prime Number";
            else if (nonPrimeFlag == 1) IsPrime = "Non-Prime Number";
            ThreadFlag = 1;
        }



    }
}
