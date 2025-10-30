namespace Application.Accounts.Dtos;

public record AccountDto
{
    public int Id { get; set; }

    public required string AccountNumber { get; set; }

    public double Amount { get; set; }
}
