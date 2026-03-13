using System;
using System.ComponentModel.Design;
using System.Data.Common;
using System.Data.SqlClient;

namespace ADO.net_sqlsommand
{
    
    internal class Program
    {

        static void Main(string[] args)
        {
            SqlConnection sc = new SqlConnection();
            SqlCommand sc1 = new SqlCommand();

            sc.ConnectionString = "Data Source=DESKTOP-O0R2CLM\\SQLEXPRESS;User ID=Bala0209Hari;Password=Haribabu*999;initial catalog = dev";
            sc1.CommandText = "Select * from employee where empid = 6";
            sc1.Connection = sc;

            sc.Open();
            Console.WriteLine("Connection Opened");
            SqlDataReader sdr = sc1.ExecuteReader();
            if(sdr.Read())
            {
                Console.WriteLine(sdr["empid"] + " " + sdr["firstname"] + " " + sdr["lastname"]);
            }
        }
    }
}
