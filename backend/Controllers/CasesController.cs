using Microsoft.AspNetCore.Mvc;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CasesController : ControllerBase
{
    [HttpGet]
    public IEnumerable<Case> Get()
    {
        List<Case> cases = new List<Case>();

        Case firstCase = new Case
        {
            Id = 1001,
            DebtorName = "James Wilson",
            OriginalBalance = 5000.00m,
            AmountPaid = 750.00m
        };

        cases.Add(firstCase);

        return cases;
    }
}