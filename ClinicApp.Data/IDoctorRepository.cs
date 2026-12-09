using System.Collections.Generic;

namespace ClinicApp.Data
{
    public interface IDoctorRepository
    {
        List<Doctor> GetAll();
        void Add(Doctor p);
        void Update(Doctor p);
        void Delete(int id);
        List<Specialty> GetSpecialties();
    }
}