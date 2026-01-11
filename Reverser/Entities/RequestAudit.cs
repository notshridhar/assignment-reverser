using System;

namespace Reverser.Entities;

public class RequestAudit
{
    public int Id { get; set; }
    public required string Input { get; set; }
    public required string Output { get; set; }
    public DateTime Timestamp { get; set; }
}
