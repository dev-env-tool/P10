using Microsoft.EntityFrameworkCore;
using PatientMicroService.Classes;
using PatientMicroService.Referential;
using static PatientMicroService.Classes.HelperEnum;

namespace PatientMicroService.Repositories
{
    public class PatientMSRepository : IPatientMSRepository
    {
        private static PatientMSReferential? _context;

        public PatientMSRepository(PatientMSReferential context)
        {
            _context = context;
        }

        public List<Patient> GetAllPatients()
        {
            IEnumerable<Patient> patients = _context.Patients;
            return patients.ToList();
        }

        public void CreatePatients(IEnumerable<Patient> patients)
        {
            if (patients != null)
            {
                foreach (var patient in patients)
                {
                    _context!.Patients.Add(patient);
                    _context.SaveChanges();
                } 
            }
        }
        public void UpdatePatients(IEnumerable<Patient> patients)
        {
            if (patients != null)
            {
                foreach (var patient in patients)
                {
                    _context.Entry(patient).State = EntityState.Modified;
                    _context.SaveChanges();
                }
            }
        }

        public void DeletePatientById(Guid id)
        {
            Patient patient = _context!.Patients.First(p => p.PatientId == id);
            if (patient != null)
            {
                _context!.Patients.Remove(patient);
                _context.SaveChanges();
            }
        }

        public Patient GetPatientById(Guid id)
        {
            var patient = _context.Patients.SingleOrDefault(c => c.PatientId == id);
            return patient;
        }

        public List<Patient> GetPatientBySurname(string surname)
        {
            IEnumerable<Patient> patients = _context.Patients.Where(p => p.PatientSurname == surname);
            return patients.ToList();
        }
    }
}
