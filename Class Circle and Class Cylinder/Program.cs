namespace Class_Circle_and_Class_Cylinder;

using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== KIEM THU LOP CIRCLE ===");

        Circle circle1 = new Circle();
        Console.WriteLine(circle1);

        Circle circle2 = new Circle(2.5);
        Console.WriteLine(circle2);

        Circle circle3 = new Circle(3.0, "blue");
        Console.WriteLine(circle3);

        circle3.Radius = 4.0;
        circle3.Color = "green";

        Console.WriteLine("Sau khi thay doi circle3:");
        Console.WriteLine(circle3);
        Console.WriteLine("Dien tich circle3 = " + circle3.GetArea());

        Console.WriteLine();

        Console.WriteLine("=== KIEM THU LOP CYLINDER ===");

        Cylinder cylinder1 = new Cylinder();
        Console.WriteLine(cylinder1);

        Cylinder cylinder2 = new Cylinder(2.0);
        Console.WriteLine(cylinder2);

        Cylinder cylinder3 = new Cylinder(2.0, 5.0);
        Console.WriteLine(cylinder3);

        Cylinder cylinder4 = new Cylinder(3.0, "yellow", 10.0);
        Console.WriteLine(cylinder4);

        cylinder4.Radius = 4.0;
        cylinder4.Color = "purple";
        cylinder4.Height = 7.0;

        Console.WriteLine("Sau khi thay doi cylinder4:");
        Console.WriteLine(cylinder4);
        Console.WriteLine("Dien tich day cylinder4 = " + cylinder4.GetArea());
        Console.WriteLine("The tich cylinder4 = " + cylinder4.GetVolume());
    }
}