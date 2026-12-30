using Microsoft.AspNetCore.Mvc;
using PatientNoteMicroService.Services;
using SharedLibrary;
using System.Runtime.ConstrainedExecution;

namespace PatientNoteMicroService.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class PatientNoteMSController : ControllerBase
    {

        private readonly IPatientNoteMSService _PatientNoteservice;

        public PatientNoteMSController(IPatientNoteMSService PatientNoteservice)
        {
            _PatientNoteservice = PatientNoteservice;
        }

        //[HttpGet]
        ////[Route("")]
        //public IEnumerable<PatientNoteDto> GetAllPatientNoteDtos()
        //{
        //    return _PatientNoteservice.GetAllPatientNoteDtos();
        //}


        [HttpGet]
        [Route("{PatientNoteDtoId}")]
        public IEnumerable<PatientNoteDto> GetPatientNoteDtosByPatientId(Guid PatientNoteDtoId)
        {
            return _PatientNoteservice.GetPatientNoteDtosByPatientId(PatientNoteDtoId);
        }

        [HttpPost]
        public void CreatePatientNoteDtos([FromBody] List<PatientNoteDto> PatientNoteDto)
        {
            PatientNoteDto PatientNoteDtoToCreate = PatientNoteDto.FirstOrDefault();

            //if (!TryValidateModel(PatientNoteDto))
            //{

            //}
            //Dictionary<string, string> modelErrorsForPatientNoteDto = _PatientNoteservice.CheckPatientNoteDtoModelErrors(PatientNoteDtoToCreate);

            //foreach (var key in modelErrorsForPatientNoteDto)
            //{
            //    string field = key.Key;
            //    string error = key.Value;

            //    ModelState.AddModelError(field, error);
            //}

            //if (ModelState.IsValid)
            //{
            //    _PatientNoteservice.CreatePatientNoteDtos(PatientNoteDto);
            //}
            //else
            //{
            //    return;
            //}   
        }

        [HttpPut]
        public void UpdatePatientNoteDto([FromBody] List<PatientNoteDto> PatientNoteDto)
        {
            _PatientNoteservice.UpdatePatientNoteDto(PatientNoteDto);
        }

        [HttpDelete]
        [Route("{PatientNoteDtoId}")]
        public void DeletePatientNoteDto(Guid PatientNoteDtoId)
        {
            _PatientNoteservice.DeletePatientNoteDtoById(PatientNoteDtoId);
        }
    }
}
