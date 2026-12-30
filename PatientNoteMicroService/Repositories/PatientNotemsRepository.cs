using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using PatientNoteMicroService.Classes;
using SharedLibrary;
using static PatientNoteMicroService.Repositories.PatientNoteMSRepository;

namespace PatientNoteMicroService.Repositories
{
    //public interface IPatientNoteMSRepository : IPatientNoteRepository<PatientNoteDto>
    //{
    //}

    public class PatientNoteMSRepository : IPatientNoteMSRepository
    {
        //public PatientNoteRepository(IOptions<PatientNoteDatabaseSettings> settings) : base(settings)
        //{
        //}


        private readonly IMongoCollection<PatientNote>? _patientNotes;

        public PatientNoteMSRepository(IMongoCollection<PatientNoteDto> context)
        {
            _patientNotes = context.Database?.GetCollection<PatientNote>("PatientNotes");
        }

        public List<PatientNote> GetAllPatientNotes()
        {
            IEnumerable<PatientNote> patients = _patientNotes.Find(FilterDefinition<PatientNote>.Empty).ToEnumerable();
            return patients.ToList();
        }

        public void CreatePatientNotes(IEnumerable<PatientNote> patientNotes)
        {
            if (patientNotes != null)
            {
                foreach (var patientNote in patientNotes)
                {
                    _patientNotes.InsertOne(patientNote);
                }
            }
        }
        public void UpdatePatientNote(PatientNote patientNote)
        {
            var patientNoteFilterToFind = GetPatientNoteFilterById(patientNote.PatientNoteId);

            if (patientNoteFilterToFind != null)
            {
                _patientNotes.ReplaceOne(patientNoteFilterToFind, patientNote);
            }
        }

        public void DeletePatientNoteById(Guid id)
        {
            var patientNote = GetPatientNoteFilterById(id);
            if (patientNote != null)
            {
                _patientNotes!.DeleteOne(patientNote);
            }
        }

        public FilterDefinition<PatientNote> GetPatientNoteFilterById(Guid id)
        {
            var filter = Builders<PatientNote>.Filter.Eq(p => p.PatientNoteId, id);
            return filter;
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
