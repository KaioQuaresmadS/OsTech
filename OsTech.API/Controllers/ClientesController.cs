using Microsoft.AspNetCore.Mvc;
using OsTech.Domain.Entities;
using OsTech.Domain.Interfaces.Repositories;

namespace OsTech.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : Controller
    {
        private readonly IClienteRepository _clienteRepository;

        public ClientesController(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        //GET: api/clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> Get()
        {
            var clientes = await _clienteRepository.GetAllAsync();
            return Ok(clientes);
        }

        //GET: api/clientes/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var cliente = await _clienteRepository.GetByIdAsync(id);

            if (cliente == null)

                return NotFound();

            return Ok(cliente);
        }

        //POST: api/clientes
        [HttpPost]
        public async Task<ActionResult<Cliente>> Post([FromBody] Cliente cliente)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _clienteRepository.AddAsync(cliente);

            //Retorna 201 com header Location
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        //PUT: api/clientes/5
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Cliente>> Put(int id, [FromBody] Cliente cliente)
        {
            if (id != cliente.Id)
                return BadRequest("Id da URL é diferente do corpo da requisição.");

            var existing = await _clienteRepository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            var updated = await _clienteRepository.UpdateAsync(cliente);
            return Ok(updated);
        }

        //DELETE: api/clientes/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _clienteRepository.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

    }
}
