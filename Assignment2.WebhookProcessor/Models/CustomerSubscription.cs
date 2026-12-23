namespace Assignment2;

public sealed record CustomerSubscription(
    string CustomerId,
    string SubscriptionStatus,
    decimal TotalAmount);
