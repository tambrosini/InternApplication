using Microsoft.AspNetCore.Mvc;
using PropertyApi.WebApi.Data;

namespace PropertyApi.WebApi.Controllers;

[ApiController]
[Route("location")]
public class HousingLocationController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public HousingLocationController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    [HttpGet("{id:int}", Name = "GetById")]
    public async Task<IActionResult> Get(int id)
    {
        var item = _context.HousingLocations.FirstOrDefault(h => h.Id == id);
        return Ok(item);
    }

    [HttpGet("", Name = "FindItemByName")]
    public async Task<IActionResult> Find(string? title)
    {
        if (string.IsNullOrEmpty(title))
        {
            return Ok(_context.HousingLocations.ToList());
        }
        else
        {
            var heroesToReturn = _context.HousingLocations.Where(x => x.Name.ToLower().Contains(title.ToLower())).ToList();
            return Ok(heroesToReturn);
        }

    }

    [HttpPost(Name = "Create")]
    public async Task<IActionResult> Create([FromBody] HousingLocation entity)
    {
        var item = _context.HousingLocations.Last();
        var nextId = item.Id + 1;
        entity.Id = nextId;
        _context.Add(entity);
        await _context.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpPut("{id:int}", Name = "Update")]
    public async Task<IActionResult> Update(int id, [FromBody] HousingLocation entity)
    {
        _context.HousingLocations.Update(entity);
        await _context.SaveChangesAsync();
        return Ok(entity);
    }

    [HttpDelete("{id:int}", Name = "DeleteById")]
    public async Task<IActionResult> Delete(int id)
    {
        var hero = _context.HousingLocations.First(x => x.Id == id);
        _context.Remove(hero);
        await _context.SaveChangesAsync();
        return Ok();
    }
}