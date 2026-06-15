namespace BackendProject.Responses;

public sealed record ApiResponse<T>(bool Success, T? Data, string? Error);

