using AutoMapper;
using DryCleaningApi.Models;
using DryCleaningAPI.DTOs;
using DryCleaningAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DryCleaningAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ServicesController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceDto>>> GetAll()
    {
        var services = await _unitOfWork.Services.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<ServiceDto>>(services));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceDto>> GetById(int id)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
            throw new KeyNotFoundException($"Услуга с ID {id} не найдена");
        return Ok(_mapper.Map<ServiceDto>(service));
    }

    [HttpPost]
    public async Task<ActionResult<ServiceDto>> Create([FromBody] CreateServiceDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var service = _mapper.Map<Service>(dto);
        await _unitOfWork.Services.AddAsync(service);
        await _unitOfWork.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = service.Id }, _mapper.Map<ServiceDto>(service));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateServiceDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
            throw new KeyNotFoundException($"Услуга с ID {id} не найдена");

        _mapper.Map(dto, service);
        _unitOfWork.Services.Update(service);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
            throw new KeyNotFoundException($"Услуга с ID {id} не найдена");

        _unitOfWork.Services.Delete(service);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }
}