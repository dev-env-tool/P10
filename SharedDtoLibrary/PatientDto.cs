using System.ComponentModel.DataAnnotations;

namespace SharedLibrary
{
    public class PatientDto
    {
        
        public Guid PatientIdDto { get; }

        [Required(ErrorMessageResourceType = typeof(PatientDtoErrorMessages), ErrorMessageResourceName = "ErrorMissingPatientBirthDateDto")]
        public DateOnly PatientBirthDateDto { get; set; }

        [Required(ErrorMessageResourceType = typeof(PatientDtoErrorMessages), ErrorMessageResourceName = "ErrorMissingPatientSurnameDto")]
        public string PatientSurnameDto { get; set; }

        [Required(ErrorMessageResourceType = typeof(PatientDtoErrorMessages), ErrorMessageResourceName = "ErrorMissingPatientNameDto")]
        public string PatientNameDto { get; set; }

        [Required(ErrorMessageResourceType = typeof(PatientDtoErrorMessages), ErrorMessageResourceName = "ErrorMissingPatientSexDto")]

        public string PatientSexDto { get; set; }

        [Required(ErrorMessageResourceType = typeof(PatientDtoErrorMessages), ErrorMessageResourceName = "ErrorMissingAdressDto")]
        public string PatientAdressDto { get; set; }

        [Required(ErrorMessageResourceType = typeof(PatientDtoErrorMessages), ErrorMessageResourceName = "ErrorMissingPhoneNumberDto")]
        public string PatientPhoneNumberDto { get; set; }


        public PatientDto(Guid patientIdDto, DateOnly patientBirthDateDto,
            string patientSurnameDto, string patientNameDto, string patientSexDto, string patientAdressDto,
            string patientPhoneNumberDto)
        {
            PatientIdDto = patientIdDto;
            PatientBirthDateDto = patientBirthDateDto;
            PatientSurnameDto = patientSurnameDto;
            PatientNameDto = patientNameDto;
            PatientSexDto = patientSexDto;
            PatientAdressDto = patientAdressDto;
            PatientPhoneNumberDto = patientPhoneNumberDto;
        }
    }


}
