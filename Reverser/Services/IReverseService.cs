using System.Collections.Generic;
using Reverser.Entities;

namespace Reverser.Services;

public interface IReverseService
{
    string ReverseWords(string input);
    void SaveAudit(string input, string output);
    List<RequestAudit> FindAudit(string? word);
}
