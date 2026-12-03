namespace SharedDtoLibrary
{
    public class PatientDto
    {

        public Guid PatientIdDto { get; set; }
        public DateOnly PatientBirthDateDto { get; set; }
        public string PatientSurnameDto { get; set; }
        public string PatientNameDto { get; set; }
        public string PatientAdressDto { get; set; }
        public string PatientPhoneNumberDto { get; set; }
        public string PatientSexDto { get; set; }

        public PatientDto(Guid patientId, DateOnly patientBirthDateDto,
            string patientSurnameDto, string patientNameDto, string patientAdressDto,
            string patientPhoneNumberDto, string patientSexDto)
        {
            PatientIdDto = patientId;
            PatientBirthDateDto = patientBirthDateDto;
            PatientSurnameDto = patientSurnameDto;
            PatientNameDto = patientNameDto;
            PatientAdressDto = patientAdressDto;
            PatientPhoneNumberDto = patientPhoneNumberDto;
            PatientSexDto = patientSexDto;
        }
    }
}
