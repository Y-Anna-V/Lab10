using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите значение градусов угла");
            int gradus = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите значение минут угла");
            int min = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Введите значение секунд угла");
            int sec = Convert.ToInt32(Console.ReadLine());

            Angle angle = new Angle(gradus, min, sec);

            double radians = angle.ToRadians(gradus, min, sec);

            Console.WriteLine($"Угол в радианах равен {radians}");
            Console.ReadKey();
        }
    }
}
