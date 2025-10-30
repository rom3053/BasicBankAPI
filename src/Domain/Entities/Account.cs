using Domain.Common;

namespace Domain.Entities;

public class Account : BaseEntity
{
    public required string AccountNumber { get; set; }

    public double AccountAmount { get; set; }
}
