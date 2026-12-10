using System.ComponentModel.DataAnnotations;

namespace SharedLibrary
{
    public class PatientDto
    {
        
        public string PatientIdDto { get; }

        [Required(ErrorMessage = "Please fill this field")]
        public DateOnly PatientBirthDateDto { get; set; }
        public string PatientSurnameDto { get; set; }
        public string PatientNameDto { get; set; }
        public string PatientSexDto { get; set; }
        public string PatientAdressDto { get; set; }
        public string PatientPhoneNumberDto { get; set; }


        public PatientDto(string patientIdDto, DateOnly patientBirthDateDto,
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
