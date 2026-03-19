namespace VaporApi.DTOs;


public record LoginRequest(string Email, string Password);

public record LoginResponse(string Token, DateTime Expiration, string Role);