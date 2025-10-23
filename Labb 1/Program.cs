using System.Buffers.Text;

namespace Labb_1
{
    //Louise Bladh, SUT25
    internal class Program
    {
        static void Main(string[] args)
        {
            Area();
            TriangleArea();

            Console.ReadKey();
        }
        static void Area()
        {
            Console.WriteLine("Beräkna arean!");
            Console.WriteLine("*************\n");

            Circle myCircle1 = new Circle(5);
            Circle myCircle2 = new Circle(6);

            Console.WriteLine("Area:\n");
            Console.WriteLine("Cirkel nr 1, med radien " + myCircle1.Radius + " har arean: " + myCircle1.GetArea() + "\n");
            Console.WriteLine("Cirkel nr 2, med radien " + myCircle2.Radius + " har arean: " + myCircle2.GetArea() + "\n");
            Console.WriteLine("Tryck enter:");
            Console.ReadKey();
            Console.Clear();
            Console.WriteLine("Beräkna volym");
            Console.WriteLine("**************\n");
            Console.WriteLine("Cirkel nr 1, med radien " + myCircle1.Radius + " har volymen: " + myCircle1.GetVolume() + "\n");
            Console.WriteLine("Cirkel nr 2 , med radien " + myCircle2.Radius + " har volymen: " + myCircle2.GetVolume() + "\n");
            Console.WriteLine("Tryck enter:");
            Console.ReadKey();
            Console.Clear();

        }
        static void TriangleArea()
        {
            
            Console.WriteLine("Nu beräknar vi arean på en triangel!");
            Console.WriteLine("**********************************\n");
            Console.WriteLine("Vilken längd på basen?");
            int base1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Vilken höjd?");
            int height1 = int.Parse(Console.ReadLine());

            Triangle myTriangle1 = new Triangle(base1, height1);


            Console.WriteLine("Arean på din triangle är: " + myTriangle1.GetTriangleArea());
        }
    }
}