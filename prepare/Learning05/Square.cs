
using System.Drawing;
using System.IO.Pipelines;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;

public class Square : Shape
{
    private double _side;
    public Square(string color, double side) : base(color)
    {
        _side = side;
    }

    public override double GetArea()
    {        
        return _side * _side;
    }
}
