using PatientNoteMicroService.Classes;
using SharedLibrary;

namespace PatientNoteMicroService.Services
{
    public interface IPatientNoteMSService
    {
        IEnumerable<PatientNoteDto> GetAllPatientNoteDtos();
        IEnumerable<PatientNoteDto> GetPatientNoteDtosByPatientId(Guid patientNoteDtoPatientId);
        IEnumerable<PatientNote> CreatePatientNoteDtos(List<PatientNoteDto> patientNotesDto);
        public IEnumerable<PatientNote> UpdatePatientNoteDto(List<PatientNoteDto> patientNotesDto);
        void DeletePatientNoteDtoById(Guid patientNotesDtoId);
        Dictionary<string, string> CheckPatientNoteDtoModelErrors(PatientNoteDto patientNoteDto);
    }
}
