using Microsoft.EntityFrameworkCore;
using PatientMicroService.Classes;
using PatientMicroService.Referential;
using SharedLibrary;
using System.Collections;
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
        public void UpdatePatient(Patient patient)
        {
            Patient patientToFind = GetPatientById(patient.PatientId);

            if (patientToFind != null)
            {
                _context.Entry(patientToFind).CurrentValues.SetValues(patient);
                _context!.SaveChangesAsync();
            }
        }

        public void DeletePatientById(Guid id)
        {
            Patient patient = GetPatientById(id);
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
