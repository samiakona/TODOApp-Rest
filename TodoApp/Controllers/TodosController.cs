using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TodoApp.DTO;
using TodoApp.Entity;
using TodoApp.Repository;

namespace TodoApp.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodosController : ControllerBase
{
    private readonly IGenericRepository<Todo> _repo;
    private readonly IMapper _mapper;

    public TodosController(IGenericRepository<Todo> repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetTodos(int pageNumber = 1, int pageSize = 10)
    {
        var todos = await _repo.GetAllAsync(pageNumber, pageSize);
        return Ok(_mapper.Map<IEnumerable<TodoDto>>(todos));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTodoById(int id)
    {
        var todo = await _repo.GetByIdAsync(id);
        if (todo == null) return NotFound();
        return Ok(_mapper.Map<TodoDto>(todo));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTodo(CreateTodoDto dto)
    {
        var todo = _mapper.Map<Todo>(dto);
        await _repo.AddAsync(todo);
        await _repo.SaveAsync();
        return CreatedAtAction(nameof(GetTodoById), new { id = todo.Id }, _mapper.Map<TodoDto>(todo));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTodo(int id, TodoDto dto)
    {
        if (id != dto.Id) return BadRequest("Mismatched Todo Id");

        var todo = await _repo.GetByIdAsync(id);
        if (todo == null) return NotFound();

        _mapper.Map(dto, todo);
        await _repo.UpdateAsync(todo);
        await _repo.SaveAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodo(int id)
    {
        await _repo.DeleteAsync(id);
        await _repo.SaveAsync();
        return NoContent();
    }
}