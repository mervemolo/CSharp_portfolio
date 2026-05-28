using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace _02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double değişkenler
            //double elmaPrice, orangePrice, strawberyPrice, potatoPrice, tomatoPrice;
            //elmaPrice = 14.85;
            //orangePrice = 20.95;
            //strawberyPrice = 45;
            //potatoPrice = 9.74;
            //tomatoPrice = 6.88;
            //Console.WriteLine("-------Elma birim fiyatı:" + elmaPrice + " TL");
            //Console.WriteLine("-------Portakal birim fiyatı:" + orangePrice + " TL");
            //Console.WriteLine("-------Çilek birim fiyatı:" + strawberyPrice + " TL");
            //Console.WriteLine("-------Patates birim fiyatı:" + potatoPrice + " TL");
            //Console.WriteLine("-------Domates birim fiyatı:" + tomatoPrice + " TL");
            //double elmaGram, orangeGram, strawberyGram, potatoGram, tomatoGram;
            //Console.WriteLine("Elmanın gramı: ");
            //elmaGram = double.Parse(Console.ReadLine());
            //Console.WriteLine("Portakalın gramı: ");
            //orangeGram = double.Parse(Console.ReadLine());
            //Console.WriteLine("Çileğin gramı: ");
            //strawberyGram = double.Parse(Console.ReadLine());
            //Console.WriteLine("Patatesin gramı: ");
            //potatoGram = double.Parse(Console.ReadLine());
            //Console.WriteLine("Domatesin gramı:");
            //tomatoGram = double.Parse(Console.ReadLine());
            //double totalPrice =( elmaGram * elmaPrice + orangeGram * orangePrice + strawberyGram * strawberyPrice + potatoGram * potatoPrice + tomatoGram * tomatoPrice)/1000;
            //Console.WriteLine();
            //Console.WriteLine("Ödemeniz gerek tutar: " +totalPrice.ToString("0.00") + " TL");
            //Console.ReadLine();
            #endregion
            #region Char Değişkenler
            char symbol;
            symbol = 'a';

            #endregion
            #region Kullanıcıdan String veri alma
            //Console.Write("İsim:");
            //string isim=Console.ReadLine();
            //Console.Write("Soyisim:");
            //string soyisim=Console.ReadLine();
            //Console.WriteLine();
            //Console.WriteLine($"Kullanıcı: {isim} {soyisim}");
            #endregion
            #region Kullanıcıdan int veri alma
            int ayakkabıFiyat, bilgisayarFiyat, sandalyeFiyat, tvfiyat;
            ayakkabıFiyat = 1000;
            bilgisayarFiyat = 20000;
            sandalyeFiyat = 5000;
            tvfiyat = 12000;
            Console.Write("Ayakkabı sayısını giriniz: ");
            int ayakkabıSayi = int.Parse(Console.ReadLine());
            Console.Write("Bilgisayar sayısını giriniz: ");
            int bilgisayarSayi = int.Parse(Console.ReadLine());
            Console.Write("Sandalye adedini giriniz: ");
            int sandalyeSayi = int.Parse(Console.ReadLine());
            Console.Write("Tv adedini giriniz: ");
            int tvSayi = int.Parse(Console.ReadLine());
            int toplamTutar = ayakkabıFiyat * ayakkabıSayi + bilgisayarFiyat * bilgisayarSayi + sandalyeFiyat * sandalyeSayi + tvfiyat * tvSayi;
            Console.WriteLine();
            Console.Write($"Ödemeniz gereken toplam tutar: ");
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine($"{toplamTutar:0.00} ₺");
            #endregion
            #region Kullanıcıdan double değer alma
            //double exam1, exam2,exam3;
            //Console.WriteLine("Lütfen 1.sınav notunu giriniz:");
            //exam1 =double.Parse(Console.ReadLine());
            //Console.WriteLine("Lütfen 2.sınav notunu giriniz:");
            //exam2 = double.Parse(Console.ReadLine());
            //Console.WriteLine("Lütfen 3.sınav notunu giriniz:");
            //exam3= double.Parse(Console.ReadLine());
            //double ortalama = (exam1 + exam2 + exam3)/3;
            //Console.WriteLine("Ortalamanız:" +ortalama.ToString("0.00"));


            #endregion
            #region Kullanıcıdan char değeri alma
            //char gender;
            //Console.WriteLine("Lütfen cinsiyet seçiniz");
            //gender=char.Parse(Console.ReadLine());
            //Console.WriteLine("Seçtiğiniz cinsiyet:" +gender);

            #endregion
            Console.WriteLine($"{toplamTutar:C}");//bölgeninpara birimini getirir
            Console.WriteLine($"{toplamTutar:N2}");//binlik ayrım
            Console.WriteLine($"{toplamTutar:0.00}");//manuel ayrım
            Console.Read();
        }
    }
}
