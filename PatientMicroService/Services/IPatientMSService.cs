using PatientMicroService.Classes;
using SharedDtoLibrary;

namespace PatientMicroService.Services
{
    public interface IPatientMSService
    {
        IEnumerable<PatientDto> GetAllPatientDtos();
        IEnumerable<PatientDto> GetPatientDtosBySurname(string surname);
        IEnumerable<Patient> CreateCar(List<PatientDto> patientsDto);
    }
}
