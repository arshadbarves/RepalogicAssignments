namespace Assignment1;

public sealed record OrderMessage(int OrderId, OrderEvent Event)
{
    public override string ToString() => $"Order {OrderId} {Event}";
}
