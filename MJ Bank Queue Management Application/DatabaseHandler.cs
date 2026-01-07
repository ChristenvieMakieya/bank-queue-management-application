using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MJ_Bank_Queue_Management_Application
{
    internal class DatabaseHandler
    {
        private readonly string connectionString =
            "Data Source=DESKTOP-TBCRTLN\\SQLEXPRESS01;Initial Catalog=MJBankQueue;Integrated Security=True;Encrypt=False";

        public void InsertServedCustomer(Customer customer)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO ServedCustomers (CustomerName, ServiceType) VALUES (@name, @type)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", customer.Name);
                    cmd.Parameters.AddWithValue("@type", customer.ServiceType);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DisplayServedCustomers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT CustomerName, ServiceType, ServedAt FROM ServedCustomers ORDER BY ServedAt DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n--- Served Customers History ---");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["CustomerName"]} | {reader["ServiceType"]} | {reader["ServedAt"]}");
                    }
                }
            }
        }
    }
}
