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
    public class CitasMedicasController : ControllerBase
    {
        private readonly SANTIContext _santiContext;
        private readonly IRepository<CmeCitaMedica> _citasRepository;
        private readonly IMapper _mapper;

        public CitasMedicasController(SANTIContext santiContext, IRepository<CmeCitaMedica> citasRepository, IMapper mapper)
        {
            _santiContext = santiContext;
            _citasRepository = citasRepository;
            _mapper = mapper;
        }

        [HttpGet("listado")]
        public async Task<List<CmeCitaMedica>> Listado()
        {
            try
            {
                var listadocitas = await _citasRepository.All().ToListAsync();
                return _mapper.Map<List<CmeCitaMedica>>(listadocitas);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        [HttpGet("porfecha")]
        public async Task<ActionResult<IEnumerable<CmeCitaMedica>>> ObtenerCitasPorFecha([FromQuery] DateTime Fecha)
        {
            // Ajusta para obtener solo por día (ignorando la hora)
            var citas = await _santiContext.CmeCitaMedicas
                .Where(c => c.FechaHora.Date == Fecha.Date)
                .ToListAsync();

            return Ok(citas);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] CmeCitaMedica cita)
        {
            // Buscar conflictos: mismo doctor, en el mismo intervalo de tiempo
            var conflicto = await _santiContext.CmeCitaMedicas.AnyAsync(c =>
                c.DoctorId == cita.DoctorId &&
                c.FechaHora < cita.FechaHora.AddMinutes(cita.Duracion) &&
                cita.FechaHora < c.FechaHora.AddMinutes(c.Duracion) // traslape
            );

            if (conflicto)
            {
                return Conflict("El doctor ya tiene una cita en ese horario.");
            }

            _santiContext.CmeCitaMedicas.Add(cita);
            await _santiContext.SaveChangesAsync();
            return Ok();
        }
    }
}
