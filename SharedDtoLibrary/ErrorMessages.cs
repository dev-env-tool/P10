using System.ComponentModel.DataAnnotations.Schema;

namespace SharedLibrary
{
    public class LoginDtoErrorMessages
    {
        public static string ErrorMissingEmail {  get; set; } = "Please fill the following parameter : Email";
        public static string ErrorNotEmail {  get; set; } = "Please enter an email address : example@address.com";
        public static string ErrorMissingPassword {  get; set; } = "Please fill the following parameter : Password";

    }
    public class PatientDtoErrorMessages
    {
        public static string ErrorMissingPatientBirthDateDto {  get; set; } = "Please fill the following parameter : Patient Birthdate";
        public static string ErrorMissingPatientSurnameDto {  get; set; } = "Please fill the following parameter : Patient Surname";
        public static string ErrorMissingPatientNameDto {  get; set; } = "Please fill the following parameter : Patient Name";
        public static string ErrorMissingPatientSexDto {  get; set; } = "Please fill the following parameter : Patient Sex";
        public static string ErrorMissingAdressDto {  get; set; } = "Please fill the following parameter : Patient Adress";
        public static string ErrorMissingPhoneNumberDto {  get; set; } = "Please fill the following parameter : Patient Phonenumber";

    }
}
