namespace AccessRefreshTokens.Abstracts;

public sealed class ApiResponse<T>
{
    public bool IsSuccess { get; set; } = true;
    public T? Data { get; set; }
    public int Status { get; set; } = 200;
}

public sealed class ApiResponse
{
    public bool IsSuccess { get; set; } = false;
    public string? Error { get; set; }
    public string TraceId { get; set; } = string.Empty;
    public string RequestId { get; set; } = string.Empty;
    public string Instance { get; set; } = string.Empty;
    public int Status { get; set; } = 400;
}
