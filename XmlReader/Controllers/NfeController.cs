using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using XmlReader.Data;
using XmlReader.Models;
using XmlReader.Services;

namespace XmlReader.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class NfeController : ControllerBase
    {
        private readonly NfeContext _nfeContext;
        private readonly NfeService _nfeService;


        public NfeController(NfeContext nfeContext, NfeService nfeService)
        {
            _nfeContext = nfeContext; 
            _nfeService = nfeService;
        }

        [HttpPost("processarNotas")]
        public async Task<IActionResult> ProcessarNotas()
        {
            var pasta = Path.Combine(Directory.GetCurrentDirectory(),"xmls");

            if(!Directory.Exists(pasta)) 
                return NotFound("Pasta não encontrada");

            var notas = await _nfeService.ProcessarArquivos(pasta);

            return Ok(notas);

        }

        [HttpGet("notas")]
        public async Task<ActionResult<IEnumerable<NfeModel>>> GetNotas()
        {
            var result = await _nfeContext.NotasFiscais.ToListAsync();

            if (result.Count == 0)
                return NotFound("Não há notas cadastradas");

            return Ok(result);
        }
    }
}
