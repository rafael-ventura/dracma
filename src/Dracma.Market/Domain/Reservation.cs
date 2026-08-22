namespace Dracma.Market.Domain;

public enum ReservationStatus { Active, Confirmed, Released }

public class Reservation
{
    public Guid              Id            { get; set; }
    public Guid              BidId         { get; set; }
    public Guid              AuctionId     { get; set; }
    public int                Quantity      { get; set; }
    public ReservationStatus Status        { get; set; }
    public string?           ReleaseReason { get; set; }
    public DateTime          CreatedAtUtc  { get; set; }
    public DateTime?         ResolvedAtUtc { get; set; }
}
