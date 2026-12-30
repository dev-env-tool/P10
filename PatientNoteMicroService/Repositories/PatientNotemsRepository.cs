using MongoDB.Driver;
using PatientNoteMicroService.Classes;
using PatientNoteMicroService.Context;

namespace PatientNoteMicroService.Repositories
{

    public class PatientNoteMSRepository : IPatientNoteMSRepository
    {

        private static MongoDbContext? _patientNotes;

        public PatientNoteMSRepository(MongoDbContext context)
        {
            _patientNotes = context;
        }

        public List<PatientNote> GetAllPatientNotes()
        {
            IEnumerable<PatientNote> patients = _patientNotes.PatientNotes.ToList();
            return patients.ToList();
        }

        public void CreatePatientNotes(IEnumerable<PatientNote> patientNotes)
        {
            if (patientNotes != null)
            {
                foreach (var patientNote in patientNotes)
                {
                    _patientNotes.PatientNotes.Add(patientNote);
                    _patientNotes.SaveChanges();
                }
            }
        }
        public void UpdatePatientNote(PatientNote patientNote)
        {
            var patientNoteFilterToFind = GetPatientNoteById(patientNote.PatientNoteId);

            if (patientNoteFilterToFind != null)
            {
                _patientNotes.PatientNotes.Append(patientNote);
                _patientNotes.SaveChanges();
            }
        }

        public void DeletePatientNoteById(Guid id)
        {
            var patientNote = GetPatientNoteById(id);
            if (patientNote != null)
            {
                _patientNotes!.PatientNotes.Remove(patientNote);
                _patientNotes.SaveChanges();
            }
        }

        public PatientNote GetPatientNoteById(Guid id)
        {
            PatientNote patientNote = _patientNotes.PatientNotes.Where(p => p.PatientNoteId == id).FirstOrDefault();
            return patientNote;
        }
    }

}


//using Microsoft.AspNetCore.DataProtection.Repositories;
//using Microsoft.Extensions.Options;
//using MongoDB.Driver;
//using PatientNoteMicroService.Classes;
//using SharedLibrary;
//using static PatientNoteMicroService.Repositories.PatientNoteRepository;

//namespace PatientNoteMicroService.Repositories
//{
//    public interface IPatientNoteRepository : IRepository<PatientNoteDto>
//    {
//    }

//    public class PatientNoteRepository : Repository<PatientNoteDto>, IPatientNoteRepository
//    {
//        public PatientNoteRepository(IOptions<PatientNoteDatabaseSettings> settings) : base(settings)
//        {
//        }


//        private static IMongoCollection<PatientNoteDto>? _context;

//        public PatientNoteRepository(IMongoCollection<PatientNoteDto> context)
//        {
//            _context = context;
//        }

//        public List<PatientNote> GetAllPatients()
//        {
//            IEnumerable<PatientNote> patients = _context.Database();
//            return patients.ToList();
//        }

//        public void CreatePatients(IEnumerable<PatientNote> patients)
//        {
//            if (patients != null)
//            {
//                foreach (var patient in patients)
//                {
//                    _context!.PatientNotes.Add(patient);
//                    _context.SaveChanges();
//                }
//            }
//        }
//        public void UpdatePatient(PatientNote patientNote)
//        {
//            PatientNote patientToFind = GetPatientById(patient.PatientId);

//            if (patientToFind != null)
//            {
//                _context.Entry(patientToFind).CurrentValues.SetValues(patient);
//                _context!.SaveChangesAsync();
//            }
//        }

//        public void DeletePatientById(Guid id)
//        {
//            Patient patient = GetPatientById(id);
//            if (patient != null)
//            {
//                _context!.PatientNotes.Remove(patient);
//                _context.SaveChanges();
//            }
//        }

//        public PatientNote GetPatientById(Guid id)
//        {
//            var patient = _context.PatientNotes.SingleOrDefault(c => c.PatientId == id);
//            return patient;
//        }

//        public List<PatientNote> GetPatientBySurname(string surname)
//        {
//            IEnumerable<PatientNote> patients = _context.PatientNotes.Where(p => p.PatientSurname == surname);
//            return patients.ToList();
//        }





//    }

//}
