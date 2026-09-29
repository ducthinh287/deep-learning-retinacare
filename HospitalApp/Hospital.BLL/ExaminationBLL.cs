using System;
using System.Collections.Generic;
using Hospital.DAL;
using Hospital.DTO;

namespace Hospital.BLL
{
    public class ExaminationBLL
    {
        private readonly ExaminationDAL _dal = new ExaminationDAL();

        public List<ExaminationDTO> GetExamsByPatient(int patientId)
        {
            return _dal.GetByPatient(patientId);
        }

        public int AddExam(ExaminationDTO ex)
        {
            if (ex.PatientID <= 0)
                throw new ArgumentException("Bệnh nhân không hợp lệ!");

            return _dal.Insert(ex);
        }
    }
}
