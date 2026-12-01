using System.Collections.Generic;
using RestApi.Models;

namespace RestApi.Validation;

public static class RequestValidator
{
    private const double MinScore = 0;
    private const double MaxScore = 100;
    private const int MinAge = 17;
    private const int MaxAge = 22;

    public static Dictionary<string, string[]> Validate(StudentRequest request, bool isCreate)
    {
        var errors = new Dictionary<string, string[]>();

        if (request.Name is null)
        {
            if (isCreate) errors["name"] = new[] { "Name is required." };
        }
        else if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors["name"] = new[] { "Name cannot be empty." };
        }
        else if (request.Name.Length > 100)
        {
            errors["name"] = new[] { "Name must be at most 100 characters." };
        }

        if (request.Score is null)
        {
            if (isCreate) errors["score"] = new[] { "Score is required." };
        }
        else if (request.Score < MinScore || request.Score > MaxScore)
        {
            errors["score"] = new[] { $"Score must be between {MinScore} and {MaxScore}." };
        }

        if (request.Age is null)
        {
            if (isCreate) errors["age"] = new[] { "Age is required." };
        }
        else if (request.Age < MinAge || request.Age > MaxAge)
        {
            errors["age"] = new[] { $"Age must be between {MinAge} and {MaxAge}." };
        }

        if (!isCreate && request.Name is null && request.Score is null && request.Age is null)
        {
            errors["body"] = new[] { "At least one field (name, score, age) must be provided." };
        }

        return errors;
    }
}