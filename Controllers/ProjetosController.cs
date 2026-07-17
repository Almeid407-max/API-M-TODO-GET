using Microsoft.AspNetCore.Mvc;
using ExoApi.Repositories;

namespace ExoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjetosController : ControllerBase
    {
        private readonly ProjetoRepository _projetoRepository;

        public ProjetosController(ProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        // Método GET para listar todos os projetos
        [HttpGet]
        public IActionResult Listar()
        {
            return Ok(_projetoRepository.Listar());
        }

        // Método GET para buscar um projeto específico pelo ID
        [HttpGet("{id}")]
        public IActionResult BuscarPorId(int id)
        {
            var projeto = _projetoRepository.BuscarPorId(id);
            
            if (projeto == null)
            {
                return NotFound();
            }
            
            return Ok(projeto);
        }
    }
}