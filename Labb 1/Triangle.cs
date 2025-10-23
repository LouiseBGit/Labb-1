using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1
{

    internal class Triangle
    {
        public int TriangleBase;         
        public int TriangleHeight;

        public Triangle(int triangleBase, int triangleHeight)
        {
            TriangleBase = triangleBase;
            TriangleHeight = triangleHeight;
        }

        public int GetTriangleArea()
        {
            int triangleArea = TriangleBase * TriangleHeight / 2;
            return triangleArea;
        }
    }

}
