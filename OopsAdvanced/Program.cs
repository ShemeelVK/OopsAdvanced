using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

interface Shape
{
    double GetArea();
}
class Circle : Shape
{
    public double Radius {  get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}
class Square : Shape
{
    public double Side { get; set; }
    public Square(double side)
    {
        Side = side;
    }
    public double GetArea()
    {
        return Side * Side;
    }
}
class Rectangle : Shape
{
    public double Length {  get; set; }
    public double Breadth { get; set; }

    public Rectangle(double length,double breadth)
    {
        Length = length;
        Breadth = breadth;
    }
    public double GetArea()
    {
        return Length * Breadth;
    }
}
class Program
{
    public static void Main()
    {
        //circle
        Console.Write("Enter the radius of the circle : ");
        double radius=double.Parse(Console.ReadLine());
        Circle c = new Circle(radius);
        Console.WriteLine($"The area of circle is {c.GetArea()}");
        Console.WriteLine();

        //square
        Console.Write("Enter the side of the square : ");
        double side=double.Parse(Console.ReadLine());
        Square s=new Square(side);
        Console.WriteLine($"The area of the square is {s.GetArea()}");
        Console.WriteLine();


        //rectangle
        Console.Write("Enter the length of the rectangle : ");
        double length=double.Parse(Console.ReadLine());
        Console.Write("Enter the breadth of the rectangle : ");
        double breadth=double.Parse(Console.ReadLine());
        Rectangle r = new Rectangle(length, breadth);
        Console.WriteLine($"The area of the rectangle is {r.GetArea()}");




    }
}