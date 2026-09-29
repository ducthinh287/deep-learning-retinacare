using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Hospital.DTO;

namespace Hospital.DAL
{
    public class ExaminationDAL
    {
        public List<ExaminationDTO> GetByPatient(int patientId)
        {
            var list = new List<ExaminationDTO>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = "SELECT ExamID, PatientID, ExamDate, ImagePath, Diagnosis, Confidence, DoctorNotes FROM Examinations WHERE PatientID = @PatientID ORDER BY ExamDate DESC";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = patientId;
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ExaminationDTO
                            {
                                ExamID = Convert.ToInt32(reader["ExamID"]),
                                PatientID = Convert.ToInt32(reader["PatientID"]),
                                ExamDate = Convert.ToDateTime(reader["ExamDate"]),
                                ImagePath = reader["ImagePath"] == DBNull.Value ? "" : reader["ImagePath"].ToString(),
                                Diagnosis = reader["Diagnosis"] == DBNull.Value ? "" : reader["Diagnosis"].ToString(),
                                Confidence = reader["Confidence"] == DBNull.Value ? 0.0 : Convert.ToDouble(reader["Confidence"]),
                                DoctorNotes = reader["DoctorNotes"] == DBNull.Value ? "" : reader["DoctorNotes"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public int Insert(ExaminationDTO ex)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                string query = @"INSERT INTO Examinations (PatientID, ImagePath, Diagnosis, Confidence, DoctorNotes) 
                                VALUES (@PatientID, @ImagePath, @Diagnosis, @Confidence, @DoctorNotes);
                                SELECT SCOPE_IDENTITY();";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@PatientID", SqlDbType.Int).Value = ex.PatientID;
                    cmd.Parameters.Add("@ImagePath", SqlDbType.NVarChar, 500).Value = (object)ex.ImagePath ?? DBNull.Value;
                    cmd.Parameters.Add("@Diagnosis", SqlDbType.NVarChar, 100).Value = (object)ex.Diagnosis ?? DBNull.Value;
                    cmd.Parameters.Add("@Confidence", SqlDbType.Float).Value = ex.Confidence;
                    cmd.Parameters.Add("@DoctorNotes", SqlDbType.NVarChar, 500).Value = (object)ex.DoctorNotes ?? DBNull.Value;

                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
    }
}
