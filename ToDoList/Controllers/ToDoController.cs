using Microsoft.AspNetCore.Mvc;

namespace ToDoList.Controllers;

[ApiController]
[Route("todo")]
public class ToDoController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ToDoController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    [HttpGet("{id:int}", Name = "GetById")]
    public async Task<IActionResult> Get(int id)
    {
        var item = _context.ToDoItems.FirstOrDefault(h => h.Id == id);
        return Ok(item);
    }

    [HttpGet("", Name = "FindItemByTitle")]
    public async Task<IActionResult> Find(string? title)
    {
        if (string.IsNullOrEmpty(title))
        {
            return Ok(_context.ToDoItems.ToList());
        }
        else
        {
            var heroesToReturn = _context.ToDoItems.Where(x => x.Title.ToLower().Contains(title.ToLower())).ToList();
            return Ok(heroesToReturn);
        }

    }

    [HttpPost(Name = "Create")]
    public async Task<IActionResult> Create([FromBody] ToDoItem entity)
    {
        var item = _context.ToDoItems.Last();
        var nextId = item.Id + 1;
        entity.Id = nextId;
        _context.Add(entity);
        await _context.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpPut("{id:int}", Name = "Update")]
    public async Task<IActionResult> Update(int id, [FromBody] ToDoItem entity)
    {
        _context.ToDoItems.Update(entity);
        await _context.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpDelete("{id:int}", Name = "DeleteById")]
    public async Task<IActionResult> Delete(int id)
    {
        var hero = _context.ToDoItems.First(x => x.Id == id);
        _context.Remove(hero);
        await _context.SaveChangesAsync();
        return Ok();
    }
}