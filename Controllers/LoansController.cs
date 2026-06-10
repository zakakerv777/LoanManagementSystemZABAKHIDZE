using LoanManagementSystem.Data;
using LoanManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly AppDbContext _context;

    public LoansController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("CreateApplication")]
    public async Task<IActionResult> CreateApplication(Loan loan)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == loan.CustomerId);

        if (customer == null)
            return NotFound("Customer not found");

        if (loan.Amount < 500 || loan.Amount > 50000)
            return BadRequest("Amount must be between 500 and 50000");

        if (loan.TermMonths < 6 || loan.TermMonths > 60)
            return BadRequest("Term must be between 6 and 60");

        loan.Status = customer.CreditScore < 300
            ? LoanStatus.Rejected
            : LoanStatus.Approved;

        loan.CreatedAt = DateTime.UtcNow;

        loan.MonthlyPayment =
            (loan.Amount / loan.TermMonths);

        _context.Loans.Add(loan);

        await _context.SaveChangesAsync();

        if (loan.Status == LoanStatus.Approved)
        {
            for (int i = 1; i <= loan.TermMonths; i++)
            {
                _context.LoanSchedules.Add(new LoanSchedule
                {
                    LoanId = loan.Id,
                    PMT = loan.MonthlyPayment,
                    Date = DateTime.UtcNow.AddMonths(i)
                });
            }

            await _context.SaveChangesAsync();
        }

        return Ok(loan);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLoan(int id)
    {
        var loan = await _context.Loans
            .FirstOrDefaultAsync(x => x.Id == id);

        if (loan == null)
            return NotFound();

        return Ok(loan);
    }
}