using Microsoft.AspNetCore.Mvc;
using PatientMicroService.Classes;
using PatientMicroService.Services;
using SharedDtoLibrary;

namespace PatientMicroService.Controllers
{


    [ApiController]
    [Route("[controller]")]
    public class PatientMSController : ControllerBase
    {

        private readonly IPatientMSService _patientservice;

        public PatientMSController(IPatientMSService patientservice)
        {
            _patientservice = patientservice;
        }

        [HttpGet(Name = "GetAllPatients")]
        public IEnumerable<PatientDto> GetAllPatientDtos([FromQuery] string patientSurname)
        {
            return _patientservice.GetAllPatientDtos();
        }
    }
}
