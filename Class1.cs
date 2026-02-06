using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prakt11_1_Turchanova
{
    public class Student
    {
        public string name;
        public double rost;
        public double ves;
        public double edd;



        public void SetEat(double eda)
        {
            double cal = eda * 1000;
            if (eda >= 5 && eda < 10)
            {

                rost -= 1;
                ves += 0.7 * (cal - 1600) / 1000;
            }
            else if (eda >= 10)
            {
                rost -= 2;
                ves += 0.5 * (cal - 1800) / 1000;
            }
            else
            {
                ves += (cal - 1500) / 1000;
            }
        }
        public double GetEat(double vs)
        {
            ves = vs;
            return ves;
        }
        public double GetVes()
        {
            return ves;
        }
    }
}
