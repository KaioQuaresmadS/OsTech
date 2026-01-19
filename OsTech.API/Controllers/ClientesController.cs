using Microsoft.AspNetCore.Mvc;
using OsTech.Domain.Entities;
using OsTech.Domain.Interfaces.Repositories;

namespace OsTech.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteRepository _clienteRepository;

        public ClientesController(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        // GET: api/Clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> Get()
        {
            var clientes = await _clienteRepository.GetAllAsync();
            return Ok(clientes);
        }

        // GET: api/Clientes/{id}
        // id agora é Guid
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Cliente>> GetById(Guid id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);
            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        // POST: api/Clientes
        [HttpPost]
        public async Task<ActionResult<Cliente>> Post([FromBody] Cliente cliente)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _clienteRepository.AddAsync(cliente);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/Clientes/{id}
        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Cliente>> Put(Guid id, [FromBody] Cliente cliente)
        {
            if (id != cliente.Id) // Guid x Guid
                return BadRequest("Id da URL é diferente do corpo da requisição.");

            var existing = await _clienteRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            var updated = await _clienteRepository.UpdateAsync(cliente);
            return Ok(updated);
        }

        // DELETE: api/Clientes/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _clienteRepository.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}

