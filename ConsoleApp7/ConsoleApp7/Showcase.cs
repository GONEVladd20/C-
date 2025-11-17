using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Barcode;
using Microsoft.VisualBasic;

namespace Vetrina1
{
    public class Vetrina
    {
        private static int id = 0;
        private static List<string[]> Barcodes = new List<string[]>();
        private static List<string[]> tmpName = new List<string[]>();

        public static void CreateShowcase(int SizeOfShowcase)
        {
            Barcodes.Add(new string[SizeOfShowcase]);
            tmpName.Add(new string[SizeOfShowcase]);
        }

        public static void AddToShowcase(int id1, string name, int id2)
        {
            try
            {
                Barcodes[id1][id2] = BarcodeHelper.GetCode(id1.ToString() + id2.ToString() + name);
                tmpName[id1][id2] = name;
            }
            catch
            {
                Console.WriteLine("Такого ID нет");
                Console.Write("Вот доступные ID на данный момент: ");
                for (int i = 0; i < id; i++)
                {
                    if (i < id - 1)
                    {
                        Console.Write($"{i}, ");
                    }
                    else
                    {
                        Console.Write(i);
                    }
                }
            }
        }
        public static string Finde(int id1, int Id2)
        {
            return Barcodes[id1][Id2];
        }
        public static void TakeAllBarcode(int id1)
        {
            int i1 = 0;
            Console.WriteLine();
            for(int i = 0; i < Barcodes[id1].Length; i++)
            {
                if (!string.IsNullOrEmpty(Barcodes[id1][i]))
                {
                    Console.WriteLine($"{i1}\n{Barcodes[id1][i]}");
                }
                i1 += 1;
            }
        }
        public static void Delete(int id1, int id2)
        {
            if (id1 < Barcodes.Count && id2 < Barcodes[id1].Length)
            {
                if (!string.IsNullOrEmpty(Barcodes[id1][id2]))
                {
                    for (int i = id2; i < Barcodes[id1].Length - 1; i++)
                    {
                        Barcodes[id1][i] = Barcodes[id1][i + 1];
                        tmpName[id1][i] = tmpName[id1][i + 1];
                    }
                    Barcodes[id1][Barcodes[id1].Length - 1] = null;
                    tmpName[id1][tmpName[id1].Length - 1] = null;
                    perebor(id1);
                }
            }
            else
            {
                Console.WriteLine("Индекс выходит за пределы массива.");
            }
        }
        private static void perebor(int id1)
        {
            for (int i = 0; i < Barcodes[id1].Length - 1; i++)
            {
                if (!string.IsNullOrEmpty(Barcodes[id1][i]))
                {
                    Barcodes[id1][ i] = BarcodeHelper.GetCode(id1.ToString() + i.ToString() + tmpName[id1][i]);
                }
            }
        }
        public static void TransferIn(int id1, int id21, int id22)
        {
            string tmp = Barcodes[id1][id21];
            Barcodes[id1][id21] = Barcodes[id1][id22];
            Barcodes[id1][id22] = tmp;
            tmp = "";
            tmp = tmpName[id1][id21];
            tmpName[id1][id21] = tmpName[id1][id22];
            tmpName[id1][id22] = tmp;
            perebor(id1);
        }
        public static void TransferOut(int id11, int id12, int id21, int id22)
        {
            string tmp = Barcodes[id11][id21];
            Barcodes[id11][id21] = Barcodes[id12][id22];
            Barcodes[id12][id22] = tmp;
            tmp = "";
            tmp = tmpName[id11][id21];
            tmpName[id11][id21] = tmpName[id12][id22];
            tmpName[id12][id22] = tmp;
            perebor(id11);
            perebor(id12);
        }


        public static void Find(string name)
        {
            bool flag = false;
            for (int i = 0; i < tmpName.Count; i++)
            {
                for (int j = 0; j < tmpName[i].Length; j++)
                {
                    if (tmpName[i][j] == name)
                    {
                        Console.WriteLine($"Нужный вам товар лежит на {i} витрине под номером {j}");
                        Console.WriteLine(Barcodes[i][j]);
                        flag = true;
                    }
                }
            }

            if (!flag)
            {
                Console.WriteLine("Такого товара нет");
            }
        }
        public static void SortID(int id1)
        {
            string[] arr = new string[Barcodes[id1].Length];
            for (int i = 0; i < Barcodes[id1].Length; i++)
            {
                arr[i] = Barcodes[id1][i];
            }
            Array.Sort(arr);
            foreach (string i in arr)
            {
                Console.WriteLine(i);
            }
        }
    }
}
