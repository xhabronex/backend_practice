using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestProject.Item;

[Route("api/[controller]")]
[ApiController]
public class testItemsController : ControllerBase
{
    private readonly dbContext _context;
    public testItemsController(dbContext context)
    {
        _context = context;
    }

    // GET: api/testItem
    [HttpGet]
    public async Task<ActionResult<IEnumerable<testItem>>> GettestItem()
    {
        return await _context.Users.ToListAsync();
    }

    // GET: api/testItem/5
    [HttpGet("{id}")]
    public async Task<ActionResult<testItem>> GettestItem(int id)
    {
        var testitem = await _context.Users.FindAsync(id);

        if (testitem == null)
        {
            return NotFound();
        }

        return testitem;
    }

    // PUT: api/testItem/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PuttestItem(int? id, testItem testitem)
    {
        if (id != testitem.id)
        {
            return BadRequest();
        }

        _context.Entry(testitem).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!testItemExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/testItem
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<testItem>> PosttestItem(testItem testitem)
    {
        _context.Users.Add(testitem);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GettestItem", new { id = testitem.id }, testitem);
    }

    // DELETE: api/testItem/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletetestItem(int? id)
    {
        var testitem = await _context.Users.FindAsync(id);
        if (testitem == null)
        {
            return NotFound();
        }

        _context.Users.Remove(testitem);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool testItemExists(int? id)
    {
        return _context.Users.Any(e => e.id == id);
    }
}
