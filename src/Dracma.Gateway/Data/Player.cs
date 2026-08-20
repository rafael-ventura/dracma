namespace Dracma.Gateway.Data;

public class Player
{
    public Guid   Id           { get; set; }
    public string Username     { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string DisplayName  { get; set; } = null!;
    public string Role         { get; set; } = null!;   // player | gamemaster
    public Guid   AccountId    { get; set; }
}
