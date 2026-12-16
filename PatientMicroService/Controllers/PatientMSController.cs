using Microsoft.AspNetCore.Mvc;
using PatientMicroService.Services;
using SharedLibrary;
using System.Runtime.ConstrainedExecution;

namespace PatientMicroService.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class PatientMSController : ControllerBase
    {

        private readonly IPatientMSService _patientservice;

        public PatientMSController(IPatientMSService patientservice)
        {
            _patientservice = patientservice;
        }

        [HttpGet]
        //[Route("")]
        public IEnumerable<PatientDto> GetAllPatientDtos()
        {
            return _patientservice.GetAllPatientDtos();
        }


        [HttpGet]
        [Route("{patientDtoId}")]
        public IEnumerable<PatientDto> GetPatientDtosById(Guid patientDtoId)
        {
            return _patientservice.GetPatientDtosById(patientDtoId);
        }

        [HttpPost]
        public void CreatePatientDtos([FromBody] List<PatientDto> patientDto)
        {
            PatientDto patientDtoToCreate = patientDto.FirstOrDefault();

            if (!TryValidateModel(patientDto))
            {

            }
            Dictionary<string, string> modelErrorsForPatientDto = _patientservice.CheckPatientDtoModelErrors(patientDtoToCreate);

            foreach (var key in modelErrorsForPatientDto)
            {
                string field = key.Key;
                string error = key.Value;

                ModelState.AddModelError(field, error);
            }

            if (ModelState.IsValid)
            {
                _patientservice.CreatePatientDtos(patientDto);
            }
            else
            {
                return;
            }   
        }

        [HttpPut]
        public void UpdatePatientDto([FromBody] List<PatientDto> patientDto)
        {
            _patientservice.UpdatePatientDto(patientDto);
        }

        [HttpDelete]
        [Route("{patientDtoId}")]
        public void DeletePatientDto(Guid patientDtoId)
        {
            _patientservice.DeletePatientDtoById(patientDtoId);
        }
    }
}
