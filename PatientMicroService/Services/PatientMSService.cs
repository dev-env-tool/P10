using PatientMicroService.Classes;
using PatientMicroService.Repositories;
using SharedLibrary;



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
        public IEnumerable<PatientDto> GetPatientDtosById(Guid patientDtoId)
        {
            IEnumerable<Patient> PatientEntities = _patientRepository.GetAllPatients().Where(p => p.PatientId == patientDtoId);
            return MapToPatientDto(PatientEntities);
        }

        public IEnumerable<Patient> CreatePatientDtos(List<PatientDto> patientsDto)
        {
            IEnumerable<Patient> patients = MapToNewPatient(patientsDto);
            _patientRepository.CreatePatients(patients);
            return patients;
        }

        public IEnumerable<Patient> UpdatePatientDto(List<PatientDto> patientsDto)
        {
            IEnumerable<Patient> patients = MapToExistingPatient(patientsDto);
            _patientRepository.UpdatePatient(patients.FirstOrDefault());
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
                patientsDto.Add(new PatientDto(patient.PatientId,patient.PatientBirthDate,patient.PatientSurname,
                    patient.PatientName, patient.PatientSex, patient.PatientAdress, patient.PatientPhoneNumber));
            }
            return patientsDto;
        }

        private static List<Patient> MapToNewPatient(IEnumerable<PatientDto> patientEntities)
        {
            List<Patient> patients = new List<Patient>();
            foreach (PatientDto patientDto in patientEntities)
            {  
                patients.Add(new Patient(Guid.NewGuid(), patientDto.PatientBirthDateDto, patientDto.PatientSurnameDto,
                    patientDto.PatientNameDto, patientDto.PatientSexDto, patientDto.PatientAdressDto,  patientDto.PatientPhoneNumberDto));
            }
            return patients;
        }

        private static List<Patient> MapToExistingPatient(IEnumerable<PatientDto> patientEntities)
        {
            List<Patient> patients = new List<Patient>();
            foreach (PatientDto patientDto in patientEntities)
            {
                patients.Add(new Patient(patientDto.PatientIdDto, patientDto.PatientBirthDateDto, patientDto.PatientSurnameDto,
                    patientDto.PatientNameDto, patientDto.PatientSexDto, patientDto.PatientAdressDto, patientDto.PatientPhoneNumberDto));
            }
            return patients;
        }

    }
}
