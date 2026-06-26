using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using System.Collections.Generic; // 💡 เพิ่มบรรทัดนี้เข้ามาเพื่อให้รู้จัก IEnumerable ครับ
using System.Threading.Tasks;    // 💡 เพิ่มบรรทัดนี้เพื่อรองรับระบบ async/await

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestdotController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestdotController(AppDbContext context)
        {
            _context = context;
        }

        // [GET] /api/Testdot
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TestItem>>> GetItems()
        {
            // 💡 ดึงข้อมูลทั้งหมดจากตาราง และใช้ ToListAsync() ตามหลัก Async
            return await _context.Testdot.OrderBy(x => x.Id).ToListAsync();
        }

        // [POST] /api/Testdot
        [HttpPost]
        public async Task<ActionResult<TestItem>> CreateItem(TestItem item)
        {
            _context.Testdot.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        // [PUT] /api/Testdot/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(int id, TestItem item)
        {
            if (id != item.Id) return BadRequest();

            _context.Entry(item).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Testdot.AnyAsync(e => e.Id == id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        // [DELETE] /api/Testdot/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _context.Testdot.FindAsync(id);
            if (item == null) return NotFound();

            _context.Testdot.Remove(item);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}