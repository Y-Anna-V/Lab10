using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Angle
    {
        int gradus;
        int min;
        int sec;

        public int Gradus
        {
            get
            {
                return gradus;
            }
            set
            {
                if (value > 360)
                {
                    gradus = value % 360;
                }
                else
                {
                    gradus = value;
                }
            }
        }
        public int Min
        {
            get
            {
                return min;
            }
            set
            {
                if (value > 59)
                {
                    Gradus += value / 60;
                    min = value % 60;
                }
                else
                {
                    min = value;
                }
            }
        }
        public int Sec
        {
            get
            {
                return sec;
            }
            set
            {
                if (value > 59)
                {
                    Min += value / 60;
                    sec = value % 60;
                }
                else
                {
                    sec = value;
                }
            }
        }

        public Angle(int gradus, int min, int sec)
        {
            this.Gradus = gradus;
            this.Min = min;
            this.Sec = sec;
        }

        public double ToRadians(int g, int m, int s)
        {
            return (double)g * Math.PI / 180 + (double)m * Math.PI / (180 * 60) + (double)s * Math.PI / (180 * 60 * 60);
        }
    }
}
