using System.Xml.Serialization;

namespace Geomeetria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine("1. Puramiidikorgus");
            Console.WriteLine("2. Ruut");
            Console.WriteLine("3. Ruutvorrand");
            string choice = Console.ReadLine();





            if (choice == "1")
            {
                Puramiidikorgus();
            }
            else if (choice == "2")
            {
                Ruut();
            }
            else if (choice == "3")
            {
                Ruutvorrand();
            }
            else
            {
                Console.WriteLine("ERROR");
            }
        }


        static void Puramiidikorgus()
        {
            Console.WriteLine("Hello");
            Console.WriteLine("Sisestage kõrguse arvu:");
            int i, j, rows;
            rows = Convert.ToInt32(Console.ReadLine());

            for (i = 1; i <= rows; i++)
            {
                for (j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
        }
        private static void Ruut()
        {
            Console.WriteLine("Sisesta ruudu suurus");
            int size = int.Parse(Console.ReadLine());
            int row = int.Parse(Console.ReadLine());
            int width = int.Parse(Console.ReadLine());


            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("\n\n");
            int area = size * size;
            int around = 4 * size;
            Console.WriteLine("Pindala on " + area);
            Console.WriteLine("Ümbermõõt on " + around);

            int area = row * width;
            int around = 2 * (row + width);

            Console.WriteLine("Pindala on " + area);
            Console.WriteLine("Ümbermõõt on " + around);

        }

        private static void Ruutvorrand()
        {
            Ruutvorrand(2);
        }

        static void Ruutvorrand(int v)
        {
            Console.WriteLine("Ruutvõrrand!");

            Console.Write("Sisesta a v''rtus: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Sisesta b v''rtus: ");
            double p = double.Parse(Console.ReadLine());

            Console.Write("Sisesta c v''rtus: ");
            double q = double.Parse(Console.ReadLine());

            Console.Write("Sisesta c v''rtus: ");
            double x = double.Parse(Console.ReadLine());


            NewMethod(a, p, q, x);

            Console.WriteLine($"x1 = {(-p + Math.Sqrt(q)) / (2 * a)}, x2 = {(-p + Math.Sqrt(q)) / (2 * a)}");

            static void NewMethod(double a, double p, double q, double x)
            {
                double z = (x - p);
                double y = (a * z(2 * 2)) + q;
            }
        }
    }
}

