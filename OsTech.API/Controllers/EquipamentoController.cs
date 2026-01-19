using Microsoft.AspNetCore.Mvc;
using OsTech.Domain.Entities;
using OsTech.Domain.Interfaces.Repositories;

namespace OsTech.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EquipamentoController : ControllerBase
    {
        private readonly IEquipamentoRepository _equipamentoRepository;

        public EquipamentoController(IEquipamentoRepository equipamentoRepository)
        {
            _equipamentoRepository = equipamentoRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Equipamento>>> Get()
        {
            var equipamentos = await _equipamentoRepository.GetAllAsync();
            return Ok(equipamentos);
        }

        //GET: api/Equipamentos/{id}
        //id = Guid
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Equipamento>> GetById(Guid id)
        {
            var equipamento = await _equipamentoRepository.GetByIdAsync(id);
                if (equipamento == null)
                    return NotFound();

            return Ok(equipamento);
        }

        //POST: api/Equipamentos
        [HttpPost]
        public async Task<ActionResult<Equipamento>> Post([FromBody] Equipamento equipamento)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _equipamentoRepository.AddAsync(equipamento);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        //PUT: api/Equipamentos/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Equipamento>> Put(Guid id, [FromBody] Equipamento equipamento)
        {
            var existing = await _equipamentoRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            var updated = await _equipamentoRepository.UpdateAsync(equipamento);
            return Ok(updated);
        }

        //DELETE: api/Equipamentos/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _equipamentoRepository.DeleteAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
