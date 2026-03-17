namespace VaporApi.Common.Models;

public record ApiErrorResponse(
    int StatusCode,
    string Message,
    string Details,
    DateTime Timestamp
);