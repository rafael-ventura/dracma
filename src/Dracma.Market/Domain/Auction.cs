namespace Dracma.Market.Domain;

public class Auction
{
    public Guid   Id          { get; set; }
    public string ItemName    { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public int    Stock       { get; set; }
    public bool   IsActive    { get; set; } = true;
}
