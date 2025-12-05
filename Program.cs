using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prototype
{
    class Program
    {
        static void Main(string[] args)
        {
            Prototype prototype = new ConcretePrototype1(1);
            Prototype clone = prototype.Clone();
            Console.WriteLine($"Original 1 (ID: {prototype.Id}) cloned.");

            prototype = new ConcretePrototype2(2);
            clone = prototype.Clone();
            Console.WriteLine($"Original 2 (ID: {prototype.Id}) cloned.");

            Console.WriteLine("\n--- Клонування Трикутника ---");

            Triangle originalTriangle = new Triangle(3, 5, 5, 8.0);
            Console.WriteLine($"Original Triangle: ID={originalTriangle.Id}, Sides: {originalTriangle.SideA}, {originalTriangle.SideB}, {originalTriangle.SideC}");

            Triangle clonedTriangle = (Triangle)originalTriangle.Clone();

            Console.WriteLine($"Cloned Triangle: ID={clonedTriangle.Id}, Sides: {clonedTriangle.SideA}, {clonedTriangle.SideB}, {clonedTriangle.SideC}");

            clonedTriangle.SideA = 100;
            Console.WriteLine("\n--- Зміна клону ---");
            Console.WriteLine($"Original SideA: {originalTriangle.SideA}");
            Console.WriteLine($"Cloned SideA: {clonedTriangle.SideA}");

            Console.ReadKey();
        }
    }

    abstract class Prototype
    {
        public int Id { get; private set; }
        public Prototype(int id)
        {
            this.Id = id;
        }
        public abstract Prototype Clone();
    }

    class ConcretePrototype1 : Prototype
    {
        public ConcretePrototype1(int id)
            : base(id)
        { }
        public override Prototype Clone()
        {
            return new ConcretePrototype1(Id);
        }
    }

    class ConcretePrototype2 : Prototype
    {
        public ConcretePrototype2(int id)
            : base(id)
        { }
        public override Prototype Clone()
        {
            return new ConcretePrototype2(Id);
        }
    }

    class Triangle : Prototype
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(int id, double a, double b, double c)
            : base(id)
        {
            SideA = a;
            SideB = b;
            SideC = c;
        }

        public override Prototype Clone()
        {
            return new Triangle(Id, SideA, SideB, SideC);

        }
    }

}