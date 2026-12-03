using PatientMicroService.Classes;

namespace PatientMicroService.Repositories
{
    public interface IPatientMSRepository
    {
        IEnumerable<Patient> GetAllPatients();
        void CreatePatient(IEnumerable<Patient> patient);
        void UpdatePatient(IEnumerable<Patient> patient);
        void DeletePatient(Guid id);
        Patient GetPatientById(Guid id);

    }
}
