using AutoMapper;
using DryCleaningApi.Models;
using DryCleaningAPI.DTOs;
using DryCleaningAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DryCleaningAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ClientsController> _logger;

    public ClientsController(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ClientsController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    // GET: api/clients
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientDto>>> GetAll()
    {
        _logger.LogInformation("Запрос списка всех клиентов");
        var clients = await _unitOfWork.Clients.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ClientDto>>(clients));
    }

    // GET: api/clients/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ClientDto>> GetById(int id)
    {
        var client = await _unitOfWork.Clients.GetByIdAsync(id);
        if (client == null)
        {
            _logger.LogWarning("Клиент с ID {Id} не найден", id);
            throw new KeyNotFoundException($"Клиент с ID {id} не найден");
        }
        return Ok(_mapper.Map<ClientDto>(client));
    }

    // POST: api/clients
    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create([FromBody] CreateClientDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var client = _mapper.Map<Client>(dto);
        await _unitOfWork.Clients.AddAsync(client);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Создан новый клиент с ID {Id}", client.Id);
        return CreatedAtAction(nameof(GetById), new { id = client.Id }, _mapper.Map<ClientDto>(client));
    }

    // PUT: api/clients/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateClientDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var client = await _unitOfWork.Clients.GetByIdAsync(id);
        if (client == null)
            throw new KeyNotFoundException($"Клиент с ID {id} не найден");

        _mapper.Map(dto, client);
        _unitOfWork.Clients.Update(client);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Обновлён клиент с ID {Id}", id);
        return NoContent();
    }

    // DELETE: api/clients/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var client = await _unitOfWork.Clients.GetByIdAsync(id);
        if (client == null)
            throw new KeyNotFoundException($"Клиент с ID {id} не найден");

        _unitOfWork.Clients.Delete(client);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Удалён клиент с ID {Id}", id);
        return NoContent();
    }
}