using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1_for_GIT_Secret_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("HEllo World - About to display the top 10 card numbers");
            String connectionString = String.Format(ConfigurationManager.ConnectionStrings["Teamplate"].ConnectionString);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DateTime today = DateTime.Today;
                string stSQL = "SELECT top 10 * FROM [dbo].[PcardReceipts]";

                using (SqlCommand command = new SqlCommand(stSQL, conn))
                {
                    command.CommandType = CommandType.Text;
                    command.CommandTimeout = 360;

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                         {
                            //code does some where here:
                            Console.WriteLine(reader["PcardNumber"].ToString());
                        }
                    }

                }
            }

            Console.WriteLine("HEllo World - Completed the display of the card numbers");

        }
    }
}
