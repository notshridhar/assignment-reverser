using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Reverser.Entities;
using Reverser.Services;

namespace Reverser.Controllers;

[ApiController]
[Route("/api/v1/reverse")]
public class ReverseController(
    ILogger<ReverseController> logger,
    IReverseService reverseService
) : ControllerBase
{
    [HttpGet("perform")]
    public string ReverseWords(string input)
    {
        logger.LogInformation("Reversal requested for - {Input}", input);
        string output = reverseService.ReverseWords(input);
        reverseService.SaveAudit(input, output);
        return output;
    }

    [HttpGet("audit")]
    public List<RequestAudit> FindAudit(string? word)
    {
        logger.LogInformation("Audit requested for word - {Word}", word);
        return reverseService.FindAudit(word);
    }
}
