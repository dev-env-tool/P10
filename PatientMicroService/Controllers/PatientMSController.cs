using Microsoft.AspNetCore.Mvc;
using PatientMicroService.Classes;
using PatientMicroService.Services;
using SharedDtoLibrary;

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
        [Route("")]
        public IEnumerable<PatientDto> GetAllPatientDtos()
        {
            return _patientservice.GetAllPatientDtos();
        }

        [HttpGet]
        [Route("{patientSurname}")]
        public IEnumerable<PatientDto> GetPatientDtosBySurname(string patientSurname)
        {
            return _patientservice.GetPatientDtosBySurname(patientSurname);
        }

        [HttpPost]
        //[Route("")]
        public void CreatePatientDtos([FromBody] List<PatientDto> patientDto)
        {
            _patientservice.CreatePatientDtos(patientDto);
        }

        [HttpPut]
        //[Route("")]
        public void UpdatePatientDtos([FromBody] List<PatientDto> patientDto)
        {
            _patientservice.UpdatePatientDtos(patientDto);
        }

        [HttpDelete]
        [Route("{patientDtoId}")]
        public void DeletePatientDto(Guid patientDtoId)
        {
            _patientservice.DeletePatientDtoById(patientDtoId);
        }
    }
}
