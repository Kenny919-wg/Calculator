using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson1
{
    internal interface Icalculator
    {
        public double Add(double Value1, double Value2);
        public double Sub(double Value1, double Value2);
        public double Math(double Value1, double Value2);
        public double Div(double Value1, double Value2);
    }
}
