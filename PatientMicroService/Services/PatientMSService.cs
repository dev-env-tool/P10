using PatientMicroService.Classes;
using PatientMicroService.Repositories;
using SharedLibrary;
using System.ComponentModel.DataAnnotations;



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


        public Dictionary<string, string> CheckPatientDtoModelErrors(PatientDto patientDto)
        {
            /// <summary>
            /// Use of a dictionnary to ease ModelState tests.
            /// [Key ,Value]
            /// [Key = Value = "ErrorMessageName" ]
            /// </summary >
            Dictionary<string, string> modelErrors = new Dictionary<string, string>();


            /// <summary>
            /// Declaration of the same ProductViewModel RegularExpression attributes
            /// to run server side attribute validation.
            /// </summary >
            var Attribute1 = new RequiredAttribute();

            if (!Attribute1.IsValid(patientDto.PatientBirthDateDto))
            {
                modelErrors.Add("", PatientDtoErrorMessages.ErrorMissingPatientBirthDateDto);
            }

            var Attribute2 = new RequiredAttribute();

            if (!Attribute2.IsValid(patientDto.PatientNameDto))
            {
                modelErrors.Add("", PatientDtoErrorMessages.ErrorMissingPatientNameDto);
            }



            var Attribute3 = new RequiredAttribute();

            if (!Attribute3.IsValid(patientDto.PatientSurnameDto))
            {
                modelErrors.Add("", PatientDtoErrorMessages.ErrorMissingPatientSurnameDto);
            }


            var Attribute4 = new RequiredAttribute();

            if (!Attribute4.IsValid(patientDto.PatientSexDto))
            {
                modelErrors.Add("", PatientDtoErrorMessages.ErrorMissingPatientSexDto);
            }

            var Attribute5 = new RequiredAttribute();

            if (!Attribute5.IsValid(patientDto.PatientAdressDto))
            {
                modelErrors.Add("", PatientDtoErrorMessages.ErrorMissingAdressDto);
            }

            var Attribute6 = new RequiredAttribute();

            if (!Attribute6.IsValid(patientDto.PatientPhoneNumberDto))
            {
                modelErrors.Add("", PatientDtoErrorMessages.ErrorMissingPhoneNumberDto);
            }

            return modelErrors;
        }
    }
}
