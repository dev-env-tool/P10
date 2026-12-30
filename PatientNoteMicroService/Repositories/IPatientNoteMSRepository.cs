using PatientNoteMicroService.Classes;

namespace PatientNoteMicroService.Repositories
{
    public interface IPatientNoteMSRepository
    {
        List<PatientNote> GetAllPatientNotes();
        PatientNote GetPatientNoteById(Guid id);
        void CreatePatientNotes(IEnumerable<PatientNote> patientNotes);
        void UpdatePatientNote(PatientNote patientNote);
        void DeletePatientNoteById(Guid id);
    }
}