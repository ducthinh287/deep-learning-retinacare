using System;
using System.Collections.Generic;
using Hospital.DAL;
using Hospital.DTO;

namespace Hospital.BLL
{
    public class PatientBLL
    {
        private readonly PatientDAL _dal = new PatientDAL();

        public List<PatientDTO> GetAllPatients()
        {
            return _dal.GetAll();
        }

        public int AddPatient(PatientDTO p)
        {
            if (string.IsNullOrWhiteSpace(p.FullName))
                throw new ArgumentException("Họ tên bệnh nhân không được để trống!");

            return _dal.Insert(p);
        }
    }
}
