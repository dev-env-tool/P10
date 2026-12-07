using PatientMicroService.Classes;

namespace PatientMicroService.Repositories
{
    public interface IPatientMSRepository
    {
        List<Patient> GetAllPatients();
        void CreatePatients(IEnumerable<Patient> patient);
        void UpdatePatients(IEnumerable<Patient> patient);
        void DeletePatientById(Guid id);
        Patient GetPatientById(Guid id);

    }
}
