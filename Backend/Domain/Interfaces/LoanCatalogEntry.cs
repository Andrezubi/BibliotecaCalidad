namespace Backend.Domain.Interfaces;

public sealed record LoanCatalogEntry(uint Id, string Title, string? Isbn,
    string? Publisher, int AvailableCopies);
