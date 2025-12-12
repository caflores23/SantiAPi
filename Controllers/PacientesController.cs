using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SANTI_API.Context;
using SANTI_API.Models;
using SANTI_API.Repository;

namespace SANTI_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly SANTIContext _santiContext;
        private readonly IRepository<PacPaciente> _pacientesRepository;
        private readonly IMapper _mapper;

        public PacientesController(SANTIContext santiContext, IRepository<PacPaciente> pacientesRepository, IMapper mapper)
        {
            _santiContext = santiContext;
            _pacientesRepository = pacientesRepository;
            _mapper = mapper;
        }
        [HttpGet("listado")]
        public async Task<List<PacPaciente>> Listado()
        {
            try
            {   
                var listadoPacientes = await _pacientesRepository.All().ToListAsync();
                return _mapper.Map<List<PacPaciente>>(listadoPacientes);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CrearPacientes([FromBody] PacPaciente paciente)
        {
            var existe = await _santiContext.PacPacientes.AnyAsync(u => u.NumeroDocumento == paciente.NumeroDocumento);
            if (existe)
                return Conflict("El paciente ya existe.");

            _santiContext.PacPacientes.Add(paciente);
            await _santiContext.SaveChangesAsync();

            return Ok(paciente);
        }

        [HttpPut("Editar/{id}")]
        public async Task<IActionResult> Editar(int id, [FromBody] PacPaciente paciente)
        {
            if (id != paciente.IdPaciente)
                return BadRequest();

            _santiContext.Entry(paciente).State = EntityState.Modified;
            await _santiContext.SaveChangesAsync();
            return Ok();
        }
    }
}
