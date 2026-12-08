using PatientMicroService.Classes;
using SharedLibrary;

namespace PatientMicroService.Services
{
    public interface IPatientMSService
    {
        IEnumerable<PatientDto> GetAllPatientDtos();
        IEnumerable<PatientDto> GetPatientDtosBySurname(string surname);
        IEnumerable<Patient> CreatePatientDtos(List<PatientDto> patientsDto);
        IEnumerable<Patient> UpdatePatientDtos(List<PatientDto> patientsDto);
        void DeletePatientDtoById(Guid patientsDtoId);
    }
}
