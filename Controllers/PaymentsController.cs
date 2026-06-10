using LoanManagementSystem.Data;
using LoanManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public PaymentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Pay(Payment payment)
    {
        if (payment.Amount <= 0)
            return BadRequest("Amount must be greater than 0");

        var loan = await _context.Loans
            .FirstOrDefaultAsync(x => x.Id == payment.LoanId);

        if (loan == null)
            return NotFound("Loan not found");

        if (loan.Status == LoanStatus.Closed)
            return BadRequest("Loan already closed");

        payment.PaymentDate = DateTime.UtcNow;

        _context.Payments.Add(payment);

        await _context.SaveChangesAsync();

        decimal totalPaid = await _context.Payments
            .Where(x => x.LoanId == payment.LoanId)
            .SumAsync(x => x.Amount);

        if (totalPaid >= loan.Amount)
        {
            loan.Status = LoanStatus.Closed;
            await _context.SaveChangesAsync();
        }

        return Ok(payment);
    }
}