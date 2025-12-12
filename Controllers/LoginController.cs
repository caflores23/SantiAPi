using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SANTI_API.Context;
using SANTI_API.Models;
using SANTI_API.Repository;

namespace SANTI_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly SANTIContext _santiContext;
        private readonly IRepository<Usuario> _usuariosRepository;
        private readonly IMapper _mapper;

        public LoginController(SANTIContext santiContext, IRepository<Usuario> usuariosRepository, IMapper mapper)
        {
            _santiContext = santiContext;
            _usuariosRepository = usuariosRepository;
            _mapper = mapper;
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = await _usuariosRepository.All()
                            .Where(p =>     p.NombreUsuario == request.Email && p.Contrasena == request.Password)
                            .ToListAsync();

                if (user.Count == 0)
                {
                    return BadRequest("Credenciales inválidas");
                }

                return Ok(new { request.Email, request.Password });
            }
            catch (Exception e)
            {
                return BadRequest($"Internal Server Error: {e.Message}");
            }
        }

        [HttpGet("listado")]
        public async Task<List<Usuario>> Listado()
        {
            try
            {
                var user = await _usuariosRepository.All().ToListAsync();

                return _mapper.Map<List<Usuario>>(user);
            }
            catch (Exception e)
            {

                throw new Exception(  e.Message);
            }
        }
    }
}
