using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algebarski_algoritmi
{
    internal class Program
    {
        static int brp;
        static int[] prosti;
        static public int nadjipoz(int x)
        {
            int y = -1;
            for (int i = 0; i < brp; i++)
            {
                if(prosti[i] == x) {  y = i; break; }
            }
            return y;
        }
        static public bool prost(int x) 
        {
            if (x < 2) return false;
            int br = 0;
            for (int i = 2; i < x; i++)
            {
                if (x % i == 0)
                {
                    br++;
                }
            }
            if (br == 0) { return true; }
            else { return false; }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Unesite broj:");
            int n = Convert.ToInt32(Console.ReadLine());
            brp = 0;
            int u = n;
            int k = 2;
            prosti = new int[50];
            int[] stprostih = new int[50];
            int v = 1;
            while (n > 1)
            {
                if ((n % k) == 0)
                {
                    int poz = nadjipoz(k);
                    if (poz > -1)
                    {
                        stprostih[poz]++;
                    }
                    else
                    {
                        prosti[brp] = k;
                        stprostih[brp] = 1;
                        brp++;
                    }
                    n = n / k;
                }
                else k++;
            }
            float y = u;
            for (int i = 0; i < brp; i++)
            {
                y = (y / prosti[i]) * (prosti[i] - 1);
            }
            Console.WriteLine("Kanonski oblik broja je:");
            Console.Write("{0} = ", u);
            for (int i = 0; i < brp; i++)
            {
                Console.Write("{0}^{1}", prosti[i], stprostih[i]);
                if(i < brp - 1) { Console.Write(" * "); }
            }
            for (int i = 0; i < brp; i++)
            {
                v *= (stprostih[i] + 1);
            }
            Console.WriteLine("\nBroj delilaca je: {0}", v);
            Console.WriteLine("Broj uzajamnih delilaca je: {0}", y);
        }
    }
}
