namespace Application.Accounts.Dtos;

public record CreateAccountDto
{
    public required string AccountNumber { get; set; }

    public double AccountAmount { get; set; }
}
