
#region problem01
//using System;

//class Car
//{
//    public int Id;
//    public string Brand;
//    public double Price;

//    public Car()
//    {
//        Id = 0;
//        Brand = "Unknown";
//        Price = 0;
//    }

//    public Car(int id)
//    {
//        Id = id;
//        Brand = "Unknown";
//        Price = 0;
//    }

//    public Car(int id, string brand)
//    {
//        Id = id;
//        Brand = brand;
//        Price = 0;
//    }

//    public Car(int id, string brand, double price)
//    {
//        Id = id;
//        Brand = brand;
//        Price = price;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Car c1 = new Car();
//        Car c2 = new Car(1);
//        Car c3 = new Car(2, "BMW");
//        Car c4 = new Car(3, "Toyota", 500000);
//    }
//}
////Answer:
////When we create a custom constructor, the compiler does not create a default constructor automatically. If we need a default constructor, we have to write it ourselves.

#endregion

#region problem02
//using System;

//class Calculator
//{
//    public int Sum(int a, int b)
//    {
//        return a + b;
//    }

//    public int Sum(int a, int b, int c)
//    {
//        return a + b + c;
//    }

//    public double Sum(double a, double b)
//    {
//        return a + b;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Calculator calc = new Calculator();

//        Console.WriteLine(calc.Sum(10, 20));
//        Console.WriteLine(calc.Sum(10, 20, 30));
//        Console.WriteLine(calc.Sum(5.5, 4.5));
//    }
//}
//Answer:

//Method overloading allows us to use the same method name with different parameters. It makes the code easier to read and allows us to use the same method for different inputs. 
#endregion

#region problem03

//using System;

//class Parent
//{
//    public int X;
//    public int Y;

//    public Parent(int x, int y)
//    {
//        X = x;
//        Y = y;
//    }
//}

//class Child : Parent
//{
//    public int Z;

//    public Child(int x, int y, int z) : base(x, y)
//    {
//        Z = z;
//    }

//    public void Display()
//    {
//        Console.WriteLine(X);
//        Console.WriteLine(Y);
//        Console.WriteLine(Z);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Child obj = new Child(10, 20, 30);
//        obj.Display();
//    }
//}
//Answer:
//Constructor chaining allows the child class to call the parent constructor using the `base` keyword.It helps initialize the inherited properties without repeating the same code. 
#endregion

#region problem04
//using System;

//class Parent
//{
//    public int X;
//    public int Y;

//    public Parent(int x, int y)
//    {
//        X = x;
//        Y = y;
//    }

//    public virtual int Product()
//    {
//        return X * Y;
//    }
//}

//class Child : Parent
//{
//    public Child(int x, int y) : base(x, y)
//    {
//    }

//    public new int Product()
//    {
//        return X * Y + 10;
//    }
//}

//class Child2 : Parent
//{
//    public Child2(int x, int y) : base(x, y)
//    {
//    }

//    public override int Product()
//    {
//        return X * Y + 10;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Child obj1 = new Child(5, 4);
//        Parent p1 = obj1;

//        Console.WriteLine(obj1.Product());
//        Console.WriteLine(p1.Product());

//        Child2 obj2 = new Child2(5, 4);
//        Parent p2 = obj2;

//        Console.WriteLine(obj2.Product());
//        Console.WriteLine(p2.Product());
//    }
//} 

//Answer:
//The `new` keyword hides the parent method, while `override` changes the implementation of a virtual method. With `override`, the method depends on the actual object type. 
#endregion

#region problem05
//using static System.Runtime.InteropServices.JavaScript.JSType;

//using System;

//class Parent
//{
//    public int X;
//    public int Y;

//    public Parent(int x, int y)
//    {
//        X = x;
//        Y = y;
//    }

//    public override string ToString()
//    {
//        return "(" + X + ", " + Y + ")";
//    }
//}

//class Child : Parent
//{
//    public int Z;

//    public Child(int x, int y, int z) : base(x, y)
//    {
//        Z = z;
//    }

//    public override string ToString()
//    {
//        return "(" + X + ", " + Y + ", " + Z + ")";
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Parent p1 = new Parent(10, 20);
//        Parent p2 = new Child(10, 20, 30);

//        Console.WriteLine(p1);
//        Console.WriteLine(p2);
//    }
//}
//Answer:
//We override `ToString()` to display the object's information in a clear way instead of showing the default class name. It also makes debugging 
#endregion easier.

#region problem06

//using System;

//interface IShape
//{
//    double Area { get; }
//    void Draw();
//}

//class Rectangle : IShape
//{
//    public double Length;
//    public double Width;

//    public Rectangle(double length, double width)
//    {
//        Length = length;
//        Width = width;
//    }

//    public double Area
//    {
//        get { return Length * Width; }
//    }

//    public void Draw()
//    {
//        Console.WriteLine("Drawing Rectangle");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Rectangle r = new Rectangle(5, 4);

//        r.Draw();
//        Console.WriteLine("Area = " + r.Area);
//    }
//}
//    //Answer:
//    //Because an interface does not have a complete implementation. It only defines the methods and properties that a class must implement. 
#endregion

#region problem07
//using System;

//interface IShape
//{
//    double Area { get; }
//    void Draw();

//    void PrintDetails()
//    {
//        Console.WriteLine("Shape Details");
//    }
//}

//class Circle : IShape
//{
//    public double Radius;

//    public Circle(double radius)
//    {
//        Radius = radius;
//    }

//    public double Area
//    {
//        get { return 3.14 * Radius * Radius; }
//    }

//    public void Draw()
//    {
//        Console.WriteLine("Drawing Circle");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Circle c = new Circle(5);

//        c.Draw();
//        Console.WriteLine("Area = " + c.Area);

//        IShape s = c;
//        s.PrintDetails();
//    }
//}
////Answer:
////Default implementations allow us to add new methods to an interface without changing all classes that implement it. This makes the code easier to update and maintain. 
#endregion

#region problem08
//using System;

//interface IMovable
//{
//    void Move();
//}

//class Car : IMovable
//{
//    public void Move()
//    {
//        Console.WriteLine("Car is moving");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Car c = new Car();

//        IMovable m = c;

//        m.Move();
//    }
//}

////Answer:

////It allows us to use different classes through the same interface. This makes the code more flexible and supports polymorphism. 
#endregion

#region problem09
//using System;

//interface IReadable
//{
//    void Read();
//}

//interface IWritable
//{
//    void Write();
//}

//class File : IReadable, IWritable
//{
//    public void Read()
//    {
//        Console.WriteLine("Reading File");
//    }

//    public void Write()
//    {
//        Console.WriteLine("Writing File");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        File f = new File();

//        f.Read();
//        f.Write();
//    }
//}
////Answer:
////C# allows a class to implement more than one interface. This allows the class to use different methods from multiple interfaces without inheriting from multiple classes. 
#endregion

#region problem10
//using System;

//abstract class Shape
//{
//    public virtual void Draw()
//    {
//        Console.WriteLine("Drawing Shape");
//    }

//    public abstract double CalculateArea();
//}

//class Rectangle : Shape
//{
//    public double Width;
//    public double Height;

//    public Rectangle(double width, double height)
//    {
//        Width = width;
//        Height = height;
//    }

//    public override void Draw()
//    {
//        Console.WriteLine("Drawing Rectangle");
//    }

//    public override double CalculateArea()
//    {
//        return Width * Height;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Rectangle r = new Rectangle(5, 4);

//        r.Draw();
//        Console.WriteLine("Area = " + r.CalculateArea());
//    }
//}
//// Answer:

////A virtual method has a default implementation and can be overridden in the derived class.
////    An abstract method has no implementation in the base class, and the derived class must override it. 
#endregion

