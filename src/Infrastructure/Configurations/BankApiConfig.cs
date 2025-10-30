namespace Infrastructure.Configurations;

public sealed class BankApiConfig
{
    public static string ConfigName => "BankApi";

    public bool UseInMemoryDatabase { get; set; }

    public ConnectionStringsConfig ConnectionStrings { get; set; } = null!;
}
