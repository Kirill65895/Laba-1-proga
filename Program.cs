using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_1_proga
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите размеры бруса в сантиметрах:");
            Console.Write("Длина: "); double longTimb = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ширина: "); double widthTimb = Convert.ToDouble(Console.ReadLine());
            Console.Write("Высота: "); double heightTimb = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("");

            Console.WriteLine("Введите размеры вытачиваемого цилиндра в сантиметрах:");
            Console.Write("Длина: "); double longCil = Convert.ToDouble(Console.ReadLine());
            Console.Write("Радиус: "); double radiusCil = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("");

            if (radiusCil > heightTimb / 2 || radiusCil > widthTimb / 2 || longCil > longTimb)
            {
                Console.WriteLine("Нарушены размеры!");
                Console.WriteLine($"r <= a/2: {radiusCil} <= {widthTimb / 2} = {radiusCil <= widthTimb / 2}");
                Console.WriteLine($"r <= b/2: {radiusCil} <= {heightTimb / 2} = {radiusCil <= heightTimb / 2}");
                Console.WriteLine($"l <= L: {longCil} <= {longTimb} = {longCil <= longTimb}");
                return;
            }

            double volumeTimb = (longTimb * widthTimb * heightTimb);
            double volumeCil = (Math.PI * Math.Pow(radiusCil, 2) * longCil);
            double wasteVolume = volumeTimb - volumeCil;
            double wastePercentageCof = volumeTimb / wasteVolume;
            double wastePercentage = 100 / wastePercentageCof;

            Console.WriteLine($"Обьем бруса: {volumeTimb:F2}");
            Console.WriteLine($"Обьем цилиндра: {volumeCil:F2}");
            Console.WriteLine($"Обьем отходов: {wasteVolume:F2}");
            Console.WriteLine($"Процент отходов: {wastePercentage:F1} % ");
            Console.ReadLine();



        }
    }
}
