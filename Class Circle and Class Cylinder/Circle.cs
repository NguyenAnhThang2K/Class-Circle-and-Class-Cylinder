namespace Class_Circle_and_Class_Cylinder;

using System;

public class Circle
{
    private double radius;
    private string color;

    public Circle()
    {
        radius = 1.0;
        color = "red";
    }

    public Circle(double radius)
    {
        this.radius = radius;
        color = "red";
    }

    public Circle(double radius, string color)
    {
        this.radius = radius;
        this.color = color;
    }

    public double Radius
    {
        get
        {
            return radius;
        }
        set
        {
            radius = value;
        }
    }

    public string Color
    {
        get
        {
            return color;
        }
        set
        {
            color = value;
        }
    }

    public double GetArea()
    {
        return Math.PI * radius * radius;
    }

    public override string ToString()
    {
        return $"Circle[radius={radius}, color={color}, area={GetArea()}]";
    }
}