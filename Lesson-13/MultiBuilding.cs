using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_13
{
    sealed class MultiBuilding:Building
    {
        int floors;

        int Floors
        {
            get
            {
                return floors;
            }
            set
            {
                if (value < 1)
                    floors = 1;
                else if (value > 150)
                    floors = 150;
                else
                    floors = value;
            }
        }

        public MultiBuilding(string address, double length, double width, double height, int floors)
            : base(address, length, width, height)
        {
            this.Floors = floors;
        }

        public string Print()
        {
            string result = base.Print();
            result += $"\n Этаж - {floors}";
            return result;
        }
    }
}
