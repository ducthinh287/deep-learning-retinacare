using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Hospital.DTO;

namespace Hospital.DAL
{
    public class PatientDAL
    {
        public List<PatientDTO> GetAll()
        {
            var list = new List<PatientDTO>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT PatientID, FullName, DateOfBirth, Gender, Phone, Address, CreatedAt FROM Patients ORDER BY PatientID DESC";
                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PatientDTO
                            {
                                PatientID = Convert.ToInt32(reader["PatientID"]),
                                FullName = reader["FullName"].ToString(),
                                DateOfBirth = reader["DateOfBirth"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DateOfBirth"]),
                                Gender = reader["Gender"] == DBNull.Value ? "" : reader["Gender"].ToString(),
                                Phone = reader["Phone"] == DBNull.Value ? "" : reader["Phone"].ToString(),
                                Address = reader["Address"] == DBNull.Value ? "" : reader["Address"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            });
                        }
                    }
                }
            }
            return list;
        }

        public int Insert(PatientDTO p)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Patients (FullName, DateOfBirth, Gender, Phone, Address) 
                                VALUES (@FullName, @DateOfBirth, @Gender, @Phone, @Address);
                                SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = p.FullName;
                    cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = (object)p.DateOfBirth ?? DBNull.Value;
                    cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 10).Value = (object)p.Gender ?? DBNull.Value;
                    cmd.Parameters.Add("@Phone", SqlDbType.VarChar, 15).Value = (object)p.Phone ?? DBNull.Value;
                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value = (object)p.Address ?? DBNull.Value;

                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}
