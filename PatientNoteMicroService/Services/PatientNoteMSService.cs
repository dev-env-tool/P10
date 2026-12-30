using PatientNoteMicroService.Classes;
using PatientNoteMicroService.Repositories;
using SharedLibrary;
using System.ComponentModel.DataAnnotations;



namespace PatientNoteMicroService.Services
{

    public class PatientNoteNoteMSService : IPatientNoteMSService
    {
        private readonly IPatientNoteMSRepository? _patientNoteRepository;

        public PatientNoteNoteMSService(IPatientNoteMSRepository patientNoteRepository)
        {
            _patientNoteRepository = patientNoteRepository;
        }

        public IEnumerable<PatientNoteDto> GetAllPatientNoteDtos()
        {
            IEnumerable<PatientNote> patientNoteEntities = _patientNoteRepository.GetAllPatientNotes();
            return MapToPatientNoteDto(patientNoteEntities);
        }

        public IEnumerable<PatientNoteDto> GetPatientNoteDtosByPatientId(Guid patientNoteDtoPatientId)
        {
            IEnumerable<PatientNote> patientNoteEntities = _patientNoteRepository.GetAllPatientNotes().Where(p => p.PatientNotePatientId == patientNoteDtoPatientId);
            return MapToPatientNoteDto(patientNoteEntities);
        }

        public IEnumerable<PatientNote> CreatePatientNoteDtos(List<PatientNoteDto> patientNotesDto)
        {
            IEnumerable<PatientNote> patientNotes = MapToNewPatientNote(patientNotesDto);
            _patientNoteRepository.CreatePatientNotes(patientNotes);
            return patientNotes;
        }

        public IEnumerable<PatientNote> UpdatePatientNoteDto(List<PatientNoteDto> patientNotesDto)
        {
            IEnumerable<PatientNote> patientNotes = MapToExistingPatientNote(patientNotesDto);
            _patientNoteRepository.UpdatePatientNote(patientNotes.FirstOrDefault());
            return patientNotes;
        }

        public void DeletePatientNoteDtoById(Guid PatientNotesDtoId)
        {
            _patientNoteRepository.DeletePatientNoteById(PatientNotesDtoId);
        }

        private static List<PatientNoteDto> MapToPatientNoteDto(IEnumerable<PatientNote> patientNoteEntities)
        {
            List<PatientNoteDto> patientNotesDto = new List<PatientNoteDto>();
            foreach (PatientNote patientNote in patientNoteEntities)
            {
                patientNotesDto.Add(new PatientNoteDto(patientNote.PatientNoteId,patientNote.PatientNotePatientId,patientNote.PatientNoteDateTime,
                    patientNote.PatientNoteContent));
            }
            return patientNotesDto;
        }

        private static List<PatientNote> MapToNewPatientNote(IEnumerable<PatientNoteDto> patientNoteEntities)
        {
            List<PatientNote> patientNotes = new List<PatientNote>();
            foreach (PatientNoteDto patientNoteDto in patientNoteEntities)
            {  
                patientNotes.Add(new PatientNote(Guid.NewGuid(), patientNoteDto.PatientNotePatientIdDto, patientNoteDto.PatientNoteDateTimeDto,
                    patientNoteDto.PatientNoteContentDto));
            }
            return patientNotes;
        }

        private static List<PatientNote> MapToExistingPatientNote(IEnumerable<PatientNoteDto> patientNoteEntities)
        {
            List<PatientNote> patientNotes = new List<PatientNote>();
            foreach (PatientNoteDto patientNoteDto in patientNoteEntities)
            {
                patientNotes.Add(new PatientNote(patientNoteDto.PatientNoteIdDto, patientNoteDto.PatientNotePatientIdDto, patientNoteDto.PatientNoteDateTimeDto,
                    patientNoteDto.PatientNoteContentDto));
            }
            return patientNotes;
        }


        public Dictionary<string, string> CheckPatientNoteDtoModelErrors(PatientNoteDto PatientNoteDto)
        {
            /// <summary>
            /// Use of a dictionnary to ease ModelState tests.
            /// [Key ,Value]
            /// [Key = Value = "ErrorMessageName" ]
            /// </summary >
            Dictionary<string, string> modelErrors = new Dictionary<string, string>();


            ///// <summary>
            ///// Declaration of the same ProductViewModel RegularExpression attributes
            ///// to run server side attribute validation.
            ///// </summary >
            //var Attribute1 = new RequiredAttribute();

            //if (!Attribute1.IsValid(PatientNoteDto.PatientNoteBirthDateDto))
            //{
            //    modelErrors.Add("", PatientNoteDtoErrorMessages.ErrorMissingPatientNoteBirthDateDto);
            //}

            //var Attribute2 = new RequiredAttribute();

            //if (!Attribute2.IsValid(PatientNoteDto.PatientNoteNameDto))
            //{
            //    modelErrors.Add("", PatientNoteDtoErrorMessages.ErrorMissingPatientNoteNameDto);
            //}



            //var Attribute3 = new RequiredAttribute();

            //if (!Attribute3.IsValid(PatientNoteDto.PatientNoteSurnameDto))
            //{
            //    modelErrors.Add("", PatientNoteDtoErrorMessages.ErrorMissingPatientNoteSurnameDto);
            //}


            //var Attribute4 = new RequiredAttribute();

            //if (!Attribute4.IsValid(PatientNoteDto.PatientNoteSexDto))
            //{
            //    modelErrors.Add("", PatientNoteDtoErrorMessages.ErrorMissingPatientNoteSexDto);
            //}

            //var Attribute5 = new RequiredAttribute();

            //if (!Attribute5.IsValid(PatientNoteDto.PatientNoteAdressDto))
            //{
            //    modelErrors.Add("", PatientNoteDtoErrorMessages.ErrorMissingAdressDto);
            //}

            //var Attribute6 = new RequiredAttribute();

            //if (!Attribute6.IsValid(PatientNoteDto.PatientNotePhoneNumberDto))
            //{
            //    modelErrors.Add("", PatientNoteDtoErrorMessages.ErrorMissingPhoneNumberDto);
            //}

            return modelErrors;
        }
    }
}
