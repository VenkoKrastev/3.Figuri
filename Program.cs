using System.Drawing;

namespace _3.Figuri
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Shape shape1 = new Circle(5);
            Shape shape2 = new Rectangle(4, 6);

            PrintShape(shape1);
            PrintShape(shape2);
        }

        static void PrintShape(Shape shape)
        {
            Console.WriteLine($"Фигура: {shape.GetType().Name}");
            Console.WriteLine($"Периметър: {shape.GetPerimeter():F2}");
            Console.WriteLine();
        }
    }
}
