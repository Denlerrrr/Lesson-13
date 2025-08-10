using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_13
{
    internal class Building
    {
        string address;
        double length;
        double width;
        double height;

        double Length
        {
            get
            {
                return length;
            }
            set
            {
                if (value > 200)
                    length = 200;
                else if (value < 20)
                    length = 20;
                else
                    length = 20;
            }

        }
        double Width
        {
            get
            {
                return width;
            }
            set
            {
                if (value > 200)
                    width = 200;
                else if (value < 20)
                    width = 20;
                else
                    width = 20;
            }
        }
        double Height
        {
            get
            {
                return height;
            }
            set
            {
                if (value > 600)
                    height = 600;
                else if (value < 4)
                    height = 4;
                else
                    height = 4;
            }
        }
        public Building(string address, double length, double width, double height)
        {
            this.address = address;
            this.length = length;
            this.width = width;
            this.height = height;
        }
        public string Print()
        {
            return $"{address} {length} {width} {height}";
        }

    }
}
