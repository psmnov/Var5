using Var5;

CompositeShapes drawing1 = new CompositeShapes();
drawing1.AddShape(new Rectangle());
drawing1.AddShape(new Triangle());
CompositeShapes drawing2 = new CompositeShapes();
drawing2.AddShape(new Circle());
drawing2.AddShape(new Rectangle());
CompositeShapes drawing3 = new CompositeShapes();
drawing3.AddShape(drawing1);
drawing3.AddShape(drawing2);
Console.WriteLine($"Total angles in drawing3: {drawing3.GetAnglesCount()}");
drawing3.ForEachShape(shape =>
{
    if (shape is ManyAnglesShape manyAnglesShape)
    {
        Console.WriteLine($"Shape with {manyAnglesShape.GetAnglesCount()} angles");
    }
    else if (shape is Circle)
    {
        Console.WriteLine("Circle shape");
    }
});
