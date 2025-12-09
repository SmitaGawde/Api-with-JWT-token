using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> Addemployee (Employees emp )
        {
            _context.employees.Add(emp);
            await _context.SaveChangesAsync();
            return Ok(emp);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> getEmployees()
        {
            return Ok(await _context.employees.ToListAsync());
        }
        // end of class
    }
}
