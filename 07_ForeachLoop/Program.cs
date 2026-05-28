using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _07_ForeachLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Foreach Döngüsü
            //1-Değişken türü
            //2-Değişken adı
            //3-ın
            //4-Liste,Koleksiyon,Dizi

            //string[] cities = { "Milano", "Roma", "Budapeşte", "Ankara", "İstanbul", "Varşova" };
            //foreach (string city in cities)
            //{
            //    Console.WriteLine(city);
            //}

            //int[] numbers = { 45, 78, 985, 635, 74, 11, 22, 33, 41, 205, 6578, 10394 };
            //foreach (int number in numbers)
            //{
            //    Console.WriteLine(number);
            //}

            //Dizideki sadece çift sayıları listeleme
            //int[] numbers = { 45, 78, 985, 635, 74, 11, 22, 33, 41, 205, 6578, 10394 };
            //foreach (int number in numbers)
            //{
            //    if (number % 2 == 0)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}


            #endregion
            #region Dizi içerisindeki sayıların toplamı
            //int[] numbers = { 45, 78, 985, 635, 74, 11, 22, 33, 41, 205, 6578, 10394 };
            //int total = 0;
            //foreach (int i in numbers)
            //{
            //    total += i;
            //}
            //Console.WriteLine(total);
            #endregion
            #region Liste
            //List<int> numbers = new List<int>()
            //{
            //    1,2,3,4,5,8
            //};
            //foreach (int i in numbers)
            //{
            //    Console.WriteLine(i);
            //}

            //Bir kelimeyi harflerine ayırma
            //string word = "Merve";
            //foreach (char s in word)
            //{
            //    Console.WriteLine(s);
            //}

            #endregion
            #region Örnek sınav sistemi uygulaması
            Console.Write("***** Sınav Uygulaması *****");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            //Sınıftaki öğrenci sayısını kullanıcıdan alma
            Console.WriteLine("-------------------------");
            Console.Write("Sınıfınızda kaç öğrenci var?");
            int studentCount=int.Parse(Console.ReadLine());
            Console.WriteLine("-------------------------");
            //Öğrenci isimlerini ve not ortalamalarını saklayacak diziler
            string[] studentName = new string[studentCount];
            double[] studentExamAverage = new double[studentCount];
            string[] basarıDurumu=new string[studentCount];
            for (int i = 0; i < studentCount; i++)
            {
                Console.Write($"{i+1}.Öğrencinin isimini giriniz:");
                studentName[i] = Console.ReadLine();
                double totalExamResult = 0;

                //Her öğrenci için 3 sınav notu girişi
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"{studentName[i]} adlı öğrencinin {j+1}. notunu giriniz: ");
                    double value=double.Parse(Console.ReadLine());
                    totalExamResult += value;


                }
                studentExamAverage[i] = totalExamResult / 3;
                Console.WriteLine();
            }
            //Öğrencilerin sınav ortalamaları ve başarı durumları
            for (int i = 0; i < studentCount; i++)
            {
                Console.WriteLine("---------------------------------------");
                Console.WriteLine($"{studentName[i]} adlı öğrencinin ortalaması: {studentExamAverage[i]}");
                if (studentExamAverage[i] > 50)
                {
                    basarıDurumu[i] = "Başarılı";
                }
                else
                {
                    basarıDurumu[i] = "Başarısız";
                }
                Console.WriteLine($"{studentName[i]} adlı öğrenci bu dersten {basarıDurumu[i]}");
                Console.WriteLine("------------------------------------------");
            }
                #endregion
            }
    }
}
