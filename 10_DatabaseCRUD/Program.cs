using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace _10_DatabaseCRUD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Kategori ekleme işlemi
            //Console.WriteLine("***** Menü Sipariş İşlem Sayfası *****");
            //Console.WriteLine();
            //Console.WriteLine("------------------------------------------");
            //Console.Write("Eklemek istediğiiz kategori adını giriniz:");
            //string categoryName = Console.ReadLine();
            //SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=EgitimKampiDb;integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("insert into Tbl_Category (CategoryName) values(@p1)", connection);
            //command.Parameters.AddWithValue("@p1",categoryName);
            //command.ExecuteNonQuery();
            //connection.Close();

            //Console.Write("Kategori başarıyla eklendi.");
            #endregion
            #region Ürün ekleme işlemi
            //Console.Write("Lütfen eklemek istediğiniz ürünün adını giriniz: ");
            //string productName = Console.ReadLine();
            //Console.Write("Eklemek istediğiniz ürünün fiyatını giriniz: ");
            //double productPrice = double.Parse(Console.ReadLine());
            //Console.Write("Lütfen eklemek istediğiniz ürünün statüsünü giriniz: ");
            //bool productStatus = bool.Parse(Console.ReadLine().ToLower());
            //SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial Catalog=EgitimKampiDb;integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("insert into Tbl_Product (ProductName,ProductPrice,ProductStatus) values (@p1,@p2,@p3)", connection);
            //command.Parameters.AddWithValue("@p1", productName);
            //command.Parameters.AddWithValue("@p2", productPrice);
            //command.Parameters.AddWithValue("@p3", productStatus);
            //command.ExecuteNonQuery();
            //connection.Close();
            //Console.WriteLine("Kategori başarıyla eklendi!");
            #endregion
            #region Ürün Listeleme İşlemi
            //SqlConnection connection = new SqlConnection("Data Source=.\\SQLEXPRESS;initial catalog=EgitimKampiDb;integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("Select * From Tbl_Product", connection);
            //SqlDataAdapter adapter = new SqlDataAdapter(command);
            //DataTable dt = new DataTable();
            //adapter.Fill(dt);
            //connection.Close();
            //foreach (DataRow dr in dt.Rows)
            //{
            //    foreach (var row in dr.ItemArray)
            //    {
            //        Console.Write(row.ToString()+" ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion
            #region Ürün silme işlemi
            //Console.Write("Silmek istediğiniz ürünün id sini giriniz: ");
            //int productId=int.Parse(Console.ReadLine());

            //SqlConnection connection = new SqlConnection("data source=.\\SQLEXPRESS;initial catalog=EgitimKampiDb;integrated security=true");
            //connection.Open();
            //SqlCommand cmd = new SqlCommand("delete from Tbl_Product where ProductId=@productId", connection);
            //cmd.Parameters.AddWithValue("@productId", productId);
            //cmd.ExecuteNonQuery();
            //Console.WriteLine("Ürün başarıyla silindi!");
            //connection.Close();
            #endregion
            #region Ürün güncelleme İşlemi
            //Console.Write("Lütfen güncellemek istediğiniz ürünün adını yazınız: ");
            //string productName=Console.ReadLine();
            //Console.Write("Lütfen güncellediğiniz fiyatı yazınız:");
            //decimal productPrice=Decimal.Parse(Console.ReadLine());

            //SqlConnection connection = new SqlConnection("data source=.\\SQLEXPRESS;initial catalog=EgitimKampiDb;integrated security=true");
            //connection.Open();
            //SqlCommand command = new SqlCommand("update Tbl_Product set ProductPrice=@p1 where ProductName=@p2",connection);
            //command.Parameters.AddWithValue("@p1", productPrice);
            //command.Parameters.AddWithValue("@p2",productName);
            //command.ExecuteNonQuery();
            //connection.Close();
            //Console.WriteLine("Güncelleme işlemi başarılı!");


            #endregion
        }
    }
}
