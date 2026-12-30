using System.ComponentModel.DataAnnotations;

namespace SharedLibrary
{
    public class PatientNoteDto
    {
        public Guid PatientNoteIdDto { get; }
        public Guid PatientNotePatientIdDto { get; }
        public DateTime PatientNoteDateTimeDto { get; }
        public string PatientNoteContentDto { get; set; }


        public PatientNoteDto(Guid patientNoteIdDto, Guid patientNotePatientIdDto,  DateTime patientNoteDateTimeDto,
            string patientNoteContentDto)
        {
            PatientNoteIdDto = patientNoteIdDto;
            PatientNotePatientIdDto = patientNotePatientIdDto;
            PatientNoteDateTimeDto = patientNoteDateTimeDto;
            PatientNoteContentDto = patientNoteContentDto;
        }
    }

}
