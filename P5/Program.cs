using System;
using System.Collections.Generic;

namespace P5
{
    public class Program
    {
        static void Main()
        {

            int n;
            while (true)
            {
                Console.WriteLine("Addad_e Khod ra Vared Konid :");
                string input = Console.ReadLine()!;
                if (int.TryParse(input, out n))
                {
                    if (IsP(n) && n <= 5)
                    {
                        Console.WriteLine("Error... lotfan adad-e zoj bozorgtar az 2 ya fard-e bozorgtar az 5 vared konid :");
                    }
                    if (n == 1)
                    {
                        Console.WriteLine("adad-e shoma na aval ast na morakaab");
                    }
                    List<int> primes = new List<int>();
                    for (int i = 2; i < n; i++)
                    {
                        if (IsP(i)) { primes.Add(i); }
                    }
                    if (n % 2 == 0 && n > 2)
                    {
                        //حدس قوی گلدباخ
                        HashSet<string> results1 = new HashSet<string>();

                        for (int i = 0; i < primes.Count; i++)
                        {
                            int p = primes[i];
                            int q = n - p;
                            if (IsP(q))
                            {
                                int[] ar = { p, q };
                                Array.Sort(ar);                               
                                string res = $"{n}={ar[0]}+{ar[1]}";
                                if (!results1.Contains(res)) results1.Add(res);
                            }
                        }
                        foreach (var s in results1) Console.WriteLine(s);
                        Console.WriteLine($"{results1.Count} halat peyda shod.");
                    }
                    else if (n > 5)
                    {
                        //حدس لموین
                        HashSet<string> results2 = new HashSet<string>();
                        for (int i = 0; i < primes.Count; i++)
                        {
                            int r = primes[i];
                            int s = (n - r) / 2;
                            if (IsP(s) && n == r + (2 * s))
                            {

                                string res = $"{n}={r}+(2*{s})";
                                if (!results2.Contains(res)) results2.Add(res);
                            }
                        }
                        //حدس ضعیف گلدباخ
                        for (int i = 0; i < primes.Count; i++)
                        {
                            int a = primes[i];
                            for (int j = 0; j < primes.Count; j++)
                            {
                                int b = primes[j];
                                for (int k = 0; k < primes.Count; k++)
                                {
                                    int c = primes[k];

                                    if (n == a + b + c)
                                    {
                                        int[] ar = { a, b, c };
                                        Array.Sort(ar);
                                        string res2 = $"{n}={ar[0]}+{ar[1]}+{ar[2]}";
                                        if (!results2.Contains(res2)) results2.Add(res2);
                                    }
                                }
                            }
                        }

                        foreach (var h in results2) Console.WriteLine(h);
                        Console.WriteLine($"{results2.Count} halat peyda shod.");


                    }
                }
                else
                {
                    Console.WriteLine("Vorudi Namotabar nist! lotfan faghat adad sahih vared konid");
                }
            }
        }
        static bool IsP(int n)
        {
            if (n < 2) { return false; }

            for (int i = 2; i * i <= n; i++)
            {
                if (n % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}