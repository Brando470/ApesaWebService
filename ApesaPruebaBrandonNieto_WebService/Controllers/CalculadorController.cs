using ApesaPruebaBrandonNieto_WebService.Interfaces;
using ApesaPruebaBrandonNieto_WebService.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApesaPruebaBrandonNieto_WebService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculadorController : ControllerBase
    {
        private readonly ICalculadorService _service;

        public CalculadorController(ICalculadorService calculadorService)
        {
            _service = calculadorService;
        }

        [HttpGet("suma")]
        public ActionResult<int> Sum(int numero1, int numero2)
        {
            return Ok(_service.Suma(numero1, numero2));
        }
    }
}
