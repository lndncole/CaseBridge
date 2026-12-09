using Microsoft.AspNetCore.Mvc;
using backend.Models;
using backend.Repositories;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CasesController : ControllerBase
{

    [HttpGet("getAllCases")]
    public List<Case> GetAllCases()
    {
        CaseRepository repository = new CaseRepository(
            "Data Source=casebridge.db;Mode=ReadWrite"
        );

        List<Case> cases = repository.GetAllCases();

        return cases;
    }

    [HttpGet("getCasesByBalance")]
    public List<Case> GetCasesByBalance(
        decimal minBalance,
        decimal maxBalance
    )
    {
        CaseRepository repository = new CaseRepository(
            "Data Source=casebridge.db;Mode=ReadWrite"
        );

        List<Case> cases = repository.GetCasesByBalance(
            minBalance,
            maxBalance
        );

        // Console.WriteLine(minBalance);


        return cases;
    }
    
}