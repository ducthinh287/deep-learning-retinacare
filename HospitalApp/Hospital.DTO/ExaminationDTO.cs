using System;

namespace Hospital.DTO
{
    public class ExaminationDTO
    {
        public int ExamID { get; set; }
        public int PatientID { get; set; }
        public DateTime ExamDate { get; set; }
        public string ImagePath { get; set; }
        public string Diagnosis { get; set; }
        public double Confidence { get; set; }
        public string DoctorNotes { get; set; }
    }
}
