using ApesaPruebaBrandonNieto_WebService.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApesaPruebaBrandonNieto_WebService.Controllers
{
    public class PersonaController : ControllerBase
    {
        private readonly IPersonaService _service;

        public PersonaController(IPersonaService calculadorService)
        {
            _service = calculadorService;
        }

        [HttpPut("guardaArchivoTextoPlano")]
        public async Task<IActionResult> Save(PersonDto persona)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _service.GuardarPersona(persona);
                return Ok("Datos guardados exitosamente.");
            }
            catch (Exception)
            {
                return StatusCode(500, "error.");
            }
        }
    }
}
