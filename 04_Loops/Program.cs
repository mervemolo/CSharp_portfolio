using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _04_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region For döngüsü
            //int i;
            //for (i = 1; i <= 5; i++)
            //{
            //    Console.WriteLine(i);
            //}
            //for (i = 1; i <= 50; i = i + 3)
            //{
            //    Console.WriteLine(i);
            //}
            //int finishValue;
            //Console.Write("Lütfen ekrana yazılmasını istediğiniz adedi giriniz: ");
            //finishValue=int.Parse(Console.ReadLine());
            //for (i = 1; i <= finishValue; i++)
            //{
            //    Console.WriteLine("Merve");
            //}
            #endregion
            #region For döngüsü ile karar yapıları
            //for (int i = 0; i <=100 ; i++)
            //{
            //    if (i%5==0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            //int totalValue = 0;
            //for (int i = 0; i <= 10; i++) {
            //    totalValue=totalValue+i;

            //}
            //Console.WriteLine(totalValue);

            //1-20 arasıdnaki çift sayıların toplamı

            //int total = 0;
            //for (int i = 1; i <= 20; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        total += i;

            //    }

            //}
            //Console.WriteLine(total);

            //1-50 arasında 7 ye tam bölünen kaç sayı var?
            //int count = 0;
            //for (int i = 1; i <= 50; i++)
            //{
            //    if(i %7 == 0)
            //    {
            //        count++;
            //    }
            //}
            //Console.WriteLine(count);

            //Her saatin sonunda 2 ye katlanan bakteriler 24 saat sonunda kaç bakteri olur?
            //int bakteri = 1;
            //for (int saat=1;saat<=24; saat++)
            //{
            //    bakteri = bakteri * 2;
            //}
            //Console.WriteLine(bakteri);
            #endregion
            #region While Döngüsü
            //int i = 5;
            //while (i<10)
            //{
            //    Console.WriteLine("Merve");
            //    i++;
            //}

            #endregion
            #region While döngüsü ile Karar yapıları
            //int i = 1;
            //while (i <= 10)
            //{
            //    if (i%3==0)
            //    {
            //        Console.WriteLine(i);

            //    }
            //    i++;        }

            //1-10 arasındaki sayıların toplamı
            //int i = 1;
            //int toplam = 0;
            //while (i <= 10)
            //{
            //    toplam=toplam+i;
            //    i++;
            //}
            //Console.WriteLine(toplam);

            #endregion
            #region Örnek Sınav Sorusu
            //Klaveden girilen 3 basamaklı sayının basamakları toplamını hesaplayan kodu yazınız.
            int sayi,birler,onlar,yuzler,toplam;
            Console.Write("3 Basamaklı bir sayı giriniz: ");
            sayi=int.Parse(Console.ReadLine());
            birler = sayi % 10;
            yuzler = sayi / 100;
            onlar = (sayi%100)/10;
            toplam = birler + onlar + yuzler;
            Console.WriteLine("Basamakları toplamı: " + toplam);

            #endregion
        }
    }
}
