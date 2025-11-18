using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ado.NET
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataAccess da = new DataAccess();
            string connectionString = 
                "Data Source=DESKTOP-55334A9;Initial Catalog=WebApiShop;Integrated Security=True;";
            bool flag = true;
            Console.WriteLine("Insert values to categories table");
            Console.WriteLine("---------------------------------");
            while (flag)
            {

                da.insertDataToCategory(connectionString);
                Console.WriteLine("Press 1 to continue and 0 to stop");
                string res = Console.ReadLine();
                if (res == "1")
                    flag = true;
                else
                    flag = false;

            }
            flag = true;
            Console.WriteLine("Insert values to products table");
            Console.WriteLine("---------------------------------");
            while (flag)
            {

                da.insertDataToProducts(connectionString);
                Console.WriteLine("Press 1 to continue and 0 to stop");
                string res = Console.ReadLine();
                if (res == "1")
                    flag = true;
                else
                    flag = false;

            }
            Console.WriteLine("---------------------------");
            da.readData(connectionString);
        }
    }
}
