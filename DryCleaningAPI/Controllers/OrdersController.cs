using AutoMapper;
using DryCleaningApi.Models;
using DryCleaningAPI.DTOs;
using DryCleaningAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DryCleaningAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IUnitOfWork unitOfWork, IMapper mapper, ILogger<OrdersController> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    // GET: api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
    {
        var orders = await _unitOfWork.Orders.GetAllAsync();
        return Ok(_mapper.Map<IEnumerable<OrderDto>>(orders));
    }

    // GET: api/orders/5
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            throw new KeyNotFoundException($"Заказ с ID {id} не найден");
        return Ok(_mapper.Map<OrderDto>(order));
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var client = await _unitOfWork.Clients.GetByIdAsync(dto.ClientId);
        if (client == null)
            throw new KeyNotFoundException($"Клиент с ID {dto.ClientId} не найден");

        var service = await _unitOfWork.Services.GetByIdAsync(dto.ServiceId);
        if (service == null)
            throw new KeyNotFoundException($"Услуга с ID {dto.ServiceId} не найдена");

        var order = _mapper.Map<Order>(dto);
        order.OrderDate = DateTime.Now;
        order.Status = "Принят";
        order.FinalPrice = service.BasePrice;

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, _mapper.Map<OrderDto>(order));
    }

    // PUT: api/orders/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            throw new KeyNotFoundException($"Заказ с ID {id} не найден");

        _mapper.Map(dto, order);
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/orders/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null)
            throw new KeyNotFoundException($"Заказ с ID {id} не найден");

        _unitOfWork.Orders.Delete(order);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }
}