namespace lab14_c_.DTOs.Responses
{
    public record ProductResponse(int Id, string Name, decimal Price);

    public record CustomerResponse(int Id, string FirstName, string LastName, string DocumentNumber, string? Email);

    public record DetailResponse(int Id, int ProductId, string ProductName, int Amount, decimal Price, decimal SubTotal);

    public record InvoiceResponse(
        int Id,
        int CustomerId,
        DateTime Date,
        string InvoiceNumber,
        decimal Total,
        IReadOnlyList<DetailResponse> Details);

    /// <summary>Resultado de operaciones masivas.</summary>
    public record BulkOperationResponse(int Affected, string Message);
}
