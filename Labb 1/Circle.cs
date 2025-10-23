using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1
    //Louise Bladh, SUT25
{
    internal class Circle
    {
        float _pi = 3.141f;
        public int Radius;

        public Circle(int radius)
        {
            Radius = radius;
        }

        public float GetArea()
        {
            float circleArea = Radius * Radius *_pi;
            return circleArea;
        }

        public float GetVolume()
        {
            float circleVolume =  (4 / 3) * _pi * (Radius * Radius * Radius);
            return circleVolume;
        }
    }
    
}
