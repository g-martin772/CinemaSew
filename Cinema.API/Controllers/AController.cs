using Cinema.Domain.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.API.Controllers;

public class AController<T>(IAsyncRepository<T> repository) : ControllerBase where T : class
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items =  await repository.ReadAllAsync();
        return Ok(items);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var item = await repository.ReadAsync(id);
        if (item == null)
        {
            return NotFound();
        }
        return Ok(item);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] T item)
    {
        var createdItem = await repository.CreateAsync(item);
        return CreatedAtAction(nameof(GetAll), createdItem);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] T item)
    {
        var existingItem = await repository.ReadAsync(id);
        if (existingItem == null)
        {
            return NotFound();
        }
        
        await repository.UpdateAsync(item);
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var item = await repository.ReadAsync(id);
        if (item == null)
        {
            return NotFound();
        }
        
        await repository.DeleteAsync(item);
        return NoContent();
    }
}
