namespace IPSClient.Objects;

/// <summary>
/// A simple request with a single `page` parameter
/// </summary>
public class SimplePagedRequest(int page) : IPagedRequest
{
    public int? page { get; set; } = page;
}
