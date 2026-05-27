namespace Class_Circle_and_Class_Cylinder;

using System;

public class Cylinder : Circle
{
    private double height;

    public Cylinder() : base()
    {
        height = 1.0;
    }

    public Cylinder(double radius) : base(radius)
    {
        height = 1.0;
    }

    public Cylinder(double radius, double height) : base(radius)
    {
        this.height = height;
    }

    public Cylinder(double radius, string color, double height) : base(radius, color)
    {
        this.height = height;
    }

    public double Height
    {
        get
        {
            return height;
        }
        set
        {
            height = value;
        }
    }

    public double GetVolume()
    {
        return GetArea() * height;
    }

    public override string ToString()
    {
        return $"Cylinder[radius={Radius}, color={Color}, height={height}, baseArea={GetArea()}, volume={GetVolume()}]";
    }
}