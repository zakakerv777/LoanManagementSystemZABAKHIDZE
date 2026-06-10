using LoanManagementSystem.Data;
using LoanManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _context;

    public CustomersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Create(Customer customer)
    {
        var age = DateTime.Now.Year - customer.BirthDate.Year;

        if (age < 18)
            return BadRequest("Customer must be at least 18 years old");

        bool exists = await _context.Customers
            .AnyAsync(x => x.PersonalNumber == customer.PersonalNumber);

        if (exists)
            return BadRequest("Personal number already exists");

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return Ok(customer);
    }

    [HttpGet("loans")]
    public async Task<IActionResult> GetLoans(int customerId)
    {
        var loans = await _context.Loans
            .Where(x => x.CustomerId == customerId)
            .ToListAsync();

        return Ok(loans);
    }
}