using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _08_Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Void Metotlar
            // Geriye değer döndürmeyen metotlar

            //void CustomerList()
            //{
            //    Console.WriteLine("Ali Yıldız");
            //    Console.WriteLine("Ayşe Yıldız");
            //    Console.WriteLine("Hakan Öztürk");
            //    Console.WriteLine("Murat Yücedağ");
            //}
            //CustomerList();

            //void Sum()
            //{
            //    int x = 1;
            //    int y = 2;
            //    int z = x + y;
            //    Console.WriteLine(z);
            //}
            //Sum();
            #endregion
            #region Geriye değer döndürmeyen parametereli metotlar

            //void WriteMethod(string name)
            //{
            //    Console.WriteLine("Hoşgeldiniz " + name);
            //}
            //WriteMethod("Merve");

            //void CustomerCard(string name,string surname)
            //{
            //    Console.WriteLine("Müşteri: " +name+" " +surname);

            //}
            //CustomerCard("Merve", "Molo");

            #endregion
            #region Geriye değer döndürmeyen int parametreli metotlar
            //void Sum(int number1,int number2,int number3)
            //{
            //    Console.WriteLine("Toplam="+(number1+number2+number3));

            //}
            //Sum(1,2,3);


            #endregion
            #region Geriye değer döndüren metotlar
            //string İsimVer()
            //{
            //    return "Merve";
            //}
            //İsimVer();
            //Console.WriteLine(İsimVer());

            //string StudentCard()
            //{
            //    string name = "Ali";
            //    string surname = "Kaya";
            //    return name + " " + surname;
            //}
            //Console.WriteLine(StudentCard());

            #endregion
            #region Geriye değer döndüren parametreli metotlar
            //string CountryCard(string countryName,string capital,string flagColor)
            //{
            //    string cardInfo = "Ülke: " + countryName + "- Başkent:" + capital + "- Bayrak Rengi:" + flagColor;
            //    return cardInfo;
            //}
            //string x, y, z;
            //Console.Write("Ülke adını giriniz: ");
            //x= Console.ReadLine();
            //Console.Write("Başkenti giriniz: ");
            //y= Console.ReadLine();
            //Console.Write("Bayrak rengini giriniz: ");
            //z= Console.ReadLine();
            //Console.WriteLine(CountryCard(x, y, z)); ;
            //Console.WriteLine(CountryCard("Türkiye","Ankara","Kırmızı-Beyaz"));
            #endregion
            #region Geriye değer döndüren int parametreli metotlar 
            //int Sum(int number1, int number2)
            //{
            //    int result = number1 + number2;
            //    return result;
            //}
            //Console.WriteLine(Sum(3, 5));



            #endregion
            #region Örnek Uygulama
            string ExamResult(int exam1, int exam2, int exam3, string student)
            {
                int result = (exam1 + exam2 + exam3) / 3;
                if (result >= 50)
                {
                    return student + " adlı öğrenci sınavı geçti.Ortalama: " + result;
                }
                else
                {
                    return student + " adlı öğrenci başarısız oldu.Ortalama " + result;
                }
            }
            Console.WriteLine(ExamResult(50, 50, 50, "Merve"));
            #endregion

        }
    }
}
