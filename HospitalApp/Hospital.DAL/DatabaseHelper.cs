using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Hospital.DAL
{
    public class DatabaseHelper
    {
        private static string _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    try
                    {
                        var cs = ConfigurationManager.ConnectionStrings["HospitalDB"];
                        if (cs != null && !string.IsNullOrEmpty(cs.ConnectionString))
                        {
                            _connectionString = cs.ConnectionString;
                        }
                    }
                    catch { }

                    if (string.IsNullOrEmpty(_connectionString))
                    {
                        // Fallback mac dinh cho SQL Server local
                        _connectionString = @"Server=.;Database=HospitalEyeCareDB;Trusted_Connection=True;";
                    }
                }
                return _connectionString;
            }
            set { _connectionString = value; }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
