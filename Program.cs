namespace Advanced_OOPsTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Shape> shapes = new List<Shape>
            {
                new Circle(3.5),
                new Square(4),
                new Rectangle(4,3)
            };
            foreach (Shape shape in shapes)
            {
                Console.WriteLine($"Area of {shape.GetType().Name} is {shape.GetArea()}");
            }
        }
    }
    interface Shape
    {
         double GetArea();
    }
    class Circle : Shape
    {
        private double radius;
        public Circle(double radius)
        {
            this.radius = radius;
        }
        public double GetArea()
        {
            return Math.PI * radius * radius;
        }
    }
    class Square :Shape
    {
        private double side;
        public Square(double side)
        {
            this.side = side;
        }
        public double GetArea()
        {
            return side * side;
        }
    }
    class Rectangle : Shape
    {
        double length, width;
        public Rectangle(double length, double width)
        {
            this.length = length;
            this.width = width;
        }
        public double GetArea()
        {
            return length * width;
        }
    }
}
