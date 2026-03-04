using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ClinicaApi.Features.Pacientes;
using ClinicaApi.Entities;

namespace ClinicaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly PacienteAppService pacienteAppService;
        public PacientesController(PacienteAppService pacienteAppService)
        {
            this.pacienteAppService = pacienteAppService;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            List<Paciente> pacientes = pacienteAppService.GetAll();
            return Ok(pacientes);
        }

        [HttpGet("GetById/{id}")]
        public IActionResult GetPorId([FromRoute] int id)
        {
            Paciente paciente = pacienteAppService.GetPorId(id);
            return Ok(paciente);
        }


        [HttpPost("PostPaciente")]
        public IActionResult Post(Paciente paciente)
        {
            string error = pacienteAppService.PostPaciente(paciente);
            if (error != null) return BadRequest(error);
            return Ok("Paciente creado exitosamente.");

        }

        [HttpPut("PutPaciente/{id}")]
        public IActionResult Put(Paciente paciente)
        {
            string error = pacienteAppService.PutPaciente(paciente);
            if (error != null) return BadRequest(error);
            return Ok("Paciente actualizado exitosamente.");
        }

        [HttpDelete("DeletePaciente/{id}")]
        public IActionResult Delete(int id)
        {
            string error = pacienteAppService.DeletePaciente(id);
            if (error != null) return BadRequest(error);
            return Ok("Paciente eliminado exitosamente.");

        }



    }
}
