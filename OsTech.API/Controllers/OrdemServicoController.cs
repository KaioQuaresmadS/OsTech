using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Tasks;
using OsTech.Domain.Entities;
using OsTech.Domain.Interfaces.Repositories;
using OsTech.Infrastructure.Repositories;
using System.Security.Policy;

namespace OsTech.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdemServicoController : ControllerBase
    {
        private readonly IOrdemServicoRepository _ordemServicoRepository;
        public OrdemServicoController(IOrdemServicoRepository ordemServicoRepository)
        {
            _ordemServicoRepository = ordemServicoRepository;
        }

        //GET: api/OrdemServico
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrdemServico>>> Get()
        {
            var ordensServico = await _ordemServicoRepository.GetAllAsync();
            return Ok(ordensServico);
        }

        //GET: api/OrdemServico/{id}
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrdemServico>> GetById(Guid id)
        {
            var ordensServico = await _ordemServicoRepository.GetByIdAsync(id);
            if (ordensServico == null)
                return NotFound();
            return Ok(ordensServico);
        }

        //POST: api/OrdemServico
        [HttpPost]
        public async Task<ActionResult<OrdemServico>> Post([FromBody] OrdemServico ordemServico)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _ordemServicoRepository.AddAsync(ordemServico);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        //PUT: api/OrdemServico/{id}
        [HttpPut("{id: guid}")]
        public async Task<ActionResult<OrdemServico>> Put(Guid id, [FromBody] OrdemServico ordemServico)
        {
            if (id != ordemServico.Id)
                return BadRequest("Id da URL é diferente do corpo da requisição.");

            var existing = await _ordemServicoRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            var updated = await _ordemServicoRepository.UpdateAsync(ordemServico);
            return Ok(updated);
        }

        // DELETE: api/OrdemServico/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _ordemServicoRepository.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
