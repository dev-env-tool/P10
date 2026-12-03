using System.Net.Mail;
using static PatientMicroService.Classes.HelperEnum;

namespace PatientMicroService.Classes
{
    public class Patient
    {
        public Guid PatientId { get; set; }
        public DateOnly PatientBirthDate { get; set; }
        public string PatientSurname { get; set; }
        public string PatientName { get; set; }
        public string PatientAdress { get; set; }
        public string PatientPhoneNumber { get; set; }
        public string PatientSex { get; set; }

        public Patient(Guid patientId, DateOnly patientBirthDate,
            string patientSurname, string patientName, string patientAdress,
            string patientPhoneNumber, string patientSex)
        {
            PatientId = patientId;
            PatientBirthDate = patientBirthDate;
            PatientSurname = patientSurname;
            PatientName = patientName;
            PatientAdress = patientAdress;
            PatientPhoneNumber = patientPhoneNumber;
            PatientSex = patientSex;
        }
    }
}
