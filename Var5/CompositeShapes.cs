using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Var5
{
    internal class CompositeShapes : IShape
    {
        List<IShape> shapes;
        public void AddShape(IShape shape)
        {
            if (shapes == null)
            {
                shapes = new List<IShape>();
            }
            shapes.Add(shape);
        }
        public void RemoveShape(IShape shape)
        {
            if (shapes != null)
            {
                shapes.Remove(shape);
            }
        }
        public int GetAnglesCount()
        {
            if (shapes == null)
            {
                return 0;
            }
            int totalAngles = 0;
            foreach (var shape in shapes)
            {
                totalAngles += shape.GetAnglesCount();
            }
            return totalAngles;
        }
        public void ForEachShape(Action<IShape> action)
        {
            if (shapes != null)
            {
                foreach (var shape in shapes)
                {
                    if (shape is CompositeShapes compositeShape)
                    {
                        compositeShape.ForEachShape(action);
                    }
                    else
                    {
                        action(shape);
                    }
                }
            }
        }
    }
}
