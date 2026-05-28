using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05_LoopsWithStars
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Alt alta 10 tane yıldız oluşturma
            //for (int i = 0; i < 10; i++) {
            //    Console.WriteLine("*");
            //}
            #endregion
            #region Yıldızlardan dik üçgen oluşturma
            //for (int i = 1; i <= 10; i++)
            //{
            //    for (int j = 1; j <= i; j++) {

            //        Console.Write("*");
            //    }
            //    Console.WriteLine();


            //}

            #endregion
            #region Yıldızlardan Ters dik üçgen oluşturma
            //for (int i = 10; i>0; i=i-1)
            //{
            //    for(int j = 1; j<=i; j++)
            //    {
            //        Console.Write("*");
            //    }
            //    Console.WriteLine();
            //}
            #endregion
            #region Yıldızlarda baklava deseni oluşturma
            int n = 5;
            for (int i = 1; i <= n; i++)
            {
                for (int j =0; j <n- i; j++)
                {
                    Console.Write(" ");
                }
                for (int k = 0; k < 2*i-1; k++)
                {
                    Console.Write("*");
                }
                
                Console.WriteLine();

               
            }
            for (int i = 1; i <= n-1; i++) {
                for (int j = n-i; j < n; j++)
                {
                    Console.Write(" ");
                }
                for (int k = 2*(n-i)-1; k>0   ; k--) {
                    Console.Write("*");
                }
                Console.WriteLine();
            
            }




            #endregion
        }
    }
}
