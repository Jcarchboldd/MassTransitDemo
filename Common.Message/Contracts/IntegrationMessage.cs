namespace Common.Message.Contracts;

public class IntegrationMessage
{
    public string Name { get; set; } = null!;
    public string Genre { get; set; } = null!;
    public decimal Price { get; set; }
}