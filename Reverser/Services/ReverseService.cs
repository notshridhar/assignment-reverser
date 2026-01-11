using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Extensions.Logging;
using Reverser.Entities;

namespace Reverser.Services;

public class ReverseService(ILogger<ReverseService> logger) : IReverseService
{
    public string ReverseWords(string input)
    {
        StringBuilder stringBuilder = new(input.Length);
        foreach (string part in input.Split(" "))
        {
            logger.LogDebug("Reversing part = {Part}", part);
            foreach (char ch in part.Reverse())
            {
                stringBuilder.Append(ch);
            }
            logger.LogDebug("Built string until now = {String}", stringBuilder);
            stringBuilder.Append(' ');
        }
        return stringBuilder.ToString();
    }

    public void SaveAudit(string input, string output)
    {
        using ApplicationContext context = new();
        RequestAudit audit = new()
        {
            Input = input,
            Output = output,
            Timestamp = DateTime.UtcNow
        };
        context.RequestAudit.Add(audit);
        context.SaveChanges();
        logger.LogInformation("Saved audit record with id = {Id}", audit.Id);
    }

    public List<RequestAudit> FindAudit(string? word)
    {
        using ApplicationContext context = new();
        List<RequestAudit> auditList = context.RequestAudit
            .Where(a => word == null || a.Input.Contains(word) || a.Output.Contains(word))
            .ToList();
        logger.LogInformation("Found {Count} audit records", auditList.Count);
        return auditList;
    }
}
