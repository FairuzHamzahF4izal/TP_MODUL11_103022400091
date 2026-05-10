using System;
using AljabarLibraries;

namespace TP_MODUL11_103022400091
{
    class Program
    {
        static void Main(string[] args)
        {
            double[] hasilKuadrat = Aljabar.HasilKuadrat(new double[] { 2, -3 });

            Console.WriteLine("Hasil Kuadrat:");
            Console.WriteLine($"({hasilKuadrat[0]}, {hasilKuadrat[1]}, {hasilKuadrat[2]})");

            double[] akar = Aljabar.AkarPersamaanKuadrat(new double[] { 1, -3, -10 });

            Console.WriteLine("\nAkar Persamaan Kuadrat:");
            Console.WriteLine($"({akar[0]}, {akar[1]})");
        }
    }
}