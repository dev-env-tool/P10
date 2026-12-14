using Microsoft.AspNetCore.Mvc;
using PatientMicroService.Services;
using SharedLibrary;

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
        //[Route("")]
        public void CreatePatientDtos([FromBody] List<PatientDto> patientDto)
        {
            _patientservice.CreatePatientDtos(patientDto);
        }

        [HttpPut]
        //[Route("")]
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
