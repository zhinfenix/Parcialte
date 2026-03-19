using Microsoft.AspNetCore.Mvc;
using Parcialte.Interfaces;
using Parcialte.Models;
using Parcialte.Services;

namespace Parcialte.Controllers
{
    [ApiController]
    [Route("api/Preguntas")] //esta mielda es pa hacer preguntas
    public class PreguntasController : ControllerBase
    {
        private readonly IPregunta _dao;
        private readonly IPreguntaService _service;

        
        public PreguntasController(IPregunta dao, IPreguntaService service)//zaqui inyecto el dao pa tin 
        {
            _dao = dao;
            _service = service;
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(Pregunta pregunta)
        {
            await _dao.Create(pregunta);
            return Ok(pregunta);
        }

       
        [HttpGet("{estado}")]
        public async Task<IActionResult> GetByStatus(string estado)
        {
            var resultado = await _dao.GetByStatus(estado);
            return Ok(resultado);
        }

        
        [HttpPost("/api/respuestas")]
        public async Task<IActionResult> CreateAnswer(Respuesta respuesta)
        {
            
            await _service.CreateAnswer(respuesta);
            return Ok(new { mensaje = "Respuesta registrada " });
        }
    }
}