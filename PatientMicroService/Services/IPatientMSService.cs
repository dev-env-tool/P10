using PatientMicroService.Classes;
using SharedLibrary;

namespace PatientMicroService.Services
{
    public interface IPatientMSService
    {
        IEnumerable<PatientDto> GetAllPatientDtos();
        IEnumerable<PatientDto> GetPatientDtosBySurname(string patientsurname);
        IEnumerable<PatientDto> GetPatientDtosById(Guid patientDtoId);
        IEnumerable<Patient> CreatePatientDtos(List<PatientDto> patientsDto);
        public IEnumerable<Patient> UpdatePatientDto(List<PatientDto> patientsDto);
        void DeletePatientDtoById(Guid patientsDtoId);
        Dictionary<string, string> CheckPatientDtoModelErrors(PatientDto patientDto);
    }
}
