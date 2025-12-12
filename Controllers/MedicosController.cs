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
    public class MedicosController : ControllerBase
    {
        private readonly SANTIContext _santiContext;
        private readonly IRepository<MedMedico> _medicosRepository;
        private readonly IMapper _mapper;

        public MedicosController(SANTIContext santiContext, IRepository<MedMedico> medicosRepository, IMapper mapper)
        {
            _santiContext = santiContext;
            _medicosRepository = medicosRepository;
            _mapper = mapper;
        }

        [HttpGet("listado")]
        public async Task<List<MedMedico>> Listado()
        {
            try
            {
                var listadoMedicos = await _medicosRepository.All().ToListAsync();
                return _mapper.Map<List<MedMedico>>(listadoMedicos);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CrearMedicos([FromBody] MedMedico medico)
        {
            var existe = await _santiContext.PacPacientes.AnyAsync(u => u.NumeroDocumento == medico.NumeroDocumento);
            if (existe)
                return Conflict("El medico ya existe.");

            _santiContext.MedMedicos.Add(medico);
            await _santiContext.SaveChangesAsync();

            return Ok(medico);
        }

        [HttpPut("Editar/{id}")]
        public async Task<IActionResult> Editar(int id, [FromBody] MedMedico medico)
        {
            if (id != medico.IdMedico)
                return BadRequest();

            _santiContext.Entry(medico).State = EntityState.Modified;
            await _santiContext.SaveChangesAsync();
            return Ok();
        }
    }
}
