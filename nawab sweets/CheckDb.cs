using System;
using MySql.Data.MySqlClient;

namespace CheckDb
{
    class Program
    {
        static void Main()
        {
            string connString = "server=localhost;database=nawab_sweets;user=root;password=sqllearner12;";
            using (var conn = new MySqlConnection(connString))
            {
                conn.Open();
                try 
                {
                    using (var cmd = new MySqlCommand("SHOW COLUMNS FROM Payments", conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine(string.Format("{0} - {1}", reader["Field"], reader["Type"]));
                        }
                    }
                } 
                catch(Exception e) 
                {
                    Console.WriteLine("Error: " + e.Message);
                }
            }
        }
    }
}
