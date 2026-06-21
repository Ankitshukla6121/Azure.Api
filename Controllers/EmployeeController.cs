using Api.Curd.Basic.Data;
using Api.Curd.Basic.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Curd.Basic.Controllers
{
   
        [Route("api/[controller]")]
        [ApiController]
        public class EmployeesController : ControllerBase
        {
            private readonly AppDbContext _context;

            public EmployeesController(AppDbContext context)
            {
                _context = context;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                return Ok(await _context.Employees.ToListAsync());
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var employee =
                    await _context.Employees.FindAsync(id);

                if (employee == null)
                    return NotFound();

                return Ok(employee);
            }

            [HttpPost]
            public async Task<IActionResult> Create(Employee employee)
            {
                _context.Employees.Add(employee);

                await _context.SaveChangesAsync();

                return Ok(employee);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id,
                Employee employee)
            {
                if (id != employee.Id)
                    return BadRequest();

                _context.Entry(employee)
                    .State = EntityState.Modified;

                await _context.SaveChangesAsync();

                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var employee =
                    await _context.Employees.FindAsync(id);

                if (employee == null)
                    return NotFound();

                _context.Employees.Remove(employee);

                await _context.SaveChangesAsync();

                return NoContent();
            }
        }
    }


