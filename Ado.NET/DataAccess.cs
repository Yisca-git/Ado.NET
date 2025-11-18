using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ado.NET
{
    internal class DataAccess
    {
        public int insertDataToCategory(string connectionString)
        {
            string categoryName;
            Console.WriteLine("Insert category name");
            categoryName=Console.ReadLine();
            string query = "INSERT INTO categories(category_name)" + "VALUES(@category_name)";
            using (SqlConnection cn = new SqlConnection(connectionString))
            using(SqlCommand cmd= new SqlCommand(query, cn))
            {
                cmd.Parameters.Add("@category_name", SqlDbType.NVarChar, 50).Value = categoryName;

                cn.Open();
                int rowsAffected=cmd.ExecuteNonQuery();
                cn.Close();
                return rowsAffected;
            }
        }

        public int insertDataToProducts(string connectionString)
        {
     
            string categoryId , name , description , price , img;

            Console.WriteLine("Insert category Id");
            categoryId = Console.ReadLine();
            Console.WriteLine("Insert product name");
            name = Console.ReadLine();
            Console.WriteLine("Insert product description");
            description = Console.ReadLine();
            Console.WriteLine("Insert product price");
            price = Console.ReadLine();
            Console.WriteLine("Insert product img path");
            img = Console.ReadLine();

            int catId;
            while (!int.TryParse(categoryId, out catId))
            {
                Console.WriteLine("Invalid category id, enter again:");
                categoryId = Console.ReadLine();
            }

            // Convert price to double
            double priceVal;
            while (!double.TryParse(price, out priceVal))
            {
                Console.WriteLine("Invalid price, enter again:");
                price = Console.ReadLine();
            }


            string query = "INSERT INTO products(category_id, name , description , price , img)" + 
                "VALUES(@category_id, @name , @description , @price , @img)";
            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = categoryId;
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = name;
                cmd.Parameters.Add("@description", SqlDbType.NVarChar,200).Value = description;
                cmd.Parameters.Add("@price", SqlDbType.Float, 50).Value = price; 
                cmd.Parameters.Add("@img", SqlDbType.NVarChar, 200).Value = img;

                cn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                cn.Close();
                return rowsAffected;
            }
        }
        public void readData(string connectionString)
        {
            string queryString = "select * from products";
            //string queryString = "select * from categories";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(queryString, connection);
                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Console.WriteLine("\t{0}\t{1}\t{2}\t{3}\t{4}\t{5}",
                            reader[0], reader[1], reader[2], reader[3], reader[4], reader[5]);
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);  
                }
                Console.ReadLine();
            }


        }


    }
}
