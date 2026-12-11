using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Var5
{
    internal interface IShape
    {
        int GetAnglesCount();
    }
    internal class ManyAnglesShape : IShape
    {
        private int anglesCount;
        public ManyAnglesShape(int anglesCount)
        {
            this.anglesCount = anglesCount;
        }
        public int GetAnglesCount()
        {
            return anglesCount;
        }
    }
    internal class Rectangle : ManyAnglesShape
    {
        public Rectangle() : base(4)
        {
        }
    }
    internal class Triangle : ManyAnglesShape
    {
        public Triangle() : base(3)
        {
        }
    }
    internal class Circle : IShape
    {
        public int GetAnglesCount()
        {
            return 0;
        }
    }
}
