namespace Consumer.API.Models;

public class VideoGame
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Genre { get; set; } = null!;
    public decimal Price { get; set; }
    public bool? IsPurchasable { get; set; }


}