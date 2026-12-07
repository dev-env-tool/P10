using PatientMicroService.Classes;
using PatientMicroService.Repositories;
using SharedDtoLibrary;
using System.Runtime.ConstrainedExecution;


namespace PatientMicroService.Services
{

    public class PatientMSService : IPatientMSService
    {
        private readonly IPatientMSRepository? _patientRepository;

        public PatientMSService(IPatientMSRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public IEnumerable<PatientDto> GetAllPatientDtos()
        {
            IEnumerable<Patient> PatientEntities = _patientRepository.GetAllPatients();
            return MapToPatientDto(PatientEntities);
        }
        public IEnumerable<PatientDto> GetPatientDtosBySurname(string surname)
        {
            IEnumerable<Patient> PatientEntities = _patientRepository.GetAllPatients().Where(p => p.PatientSurname == surname);
            return MapToPatientDto(PatientEntities);
        }

        public IEnumerable<Patient> CreatePatientDtos(List<PatientDto> patientsDto)
        {
            IEnumerable<Patient> patients = MapToPatient(patientsDto);
            _patientRepository.CreatePatients(patients);
            return patients;
        }

        public IEnumerable<Patient> UpdatePatientDtos(List<PatientDto> patientsDto)
        {
            IEnumerable<Patient> patients = MapToPatient(patientsDto);
            _patientRepository.UpdatePatients(patients);
            return patients;
        }

        public void DeletePatientDtoById(Guid patientsDtoId)
        {
            _patientRepository.DeletePatientById(patientsDtoId);
        }

        private static List<PatientDto> MapToPatientDto(IEnumerable<Patient> patientEntities)
        {
            List<PatientDto> patientsDto = new List<PatientDto>();
            foreach (Patient patient in patientEntities)
            {
                patientsDto.Add(new PatientDto(patient.PatientId.ToString(),patient.PatientBirthDate,patient.PatientSurname,
                    patient.PatientName,patient.PatientAdress,patient.PatientSex,patient.PatientPhoneNumber));
            }
            return patientsDto;
        }

        private static List<Patient> MapToPatient(IEnumerable<PatientDto> patientEntities)
        {
            List<Patient> patients = new List<Patient>();
            foreach (PatientDto patientDto in patientEntities)
            {  
                patients.Add(new Patient(Guid.NewGuid(), patientDto.PatientBirthDateDto, patientDto.PatientSurnameDto,
                    patientDto.PatientNameDto, patientDto.PatientAdressDto, patientDto.PatientSexDto, patientDto.PatientPhoneNumberDto));
            }
            return patients;
        }

    }
}
