using Assignment2;

const string inputA = """
{
  "CustomerId": "CUST-999",
  "SubscriptionStatus": "Active",
  "TotalAmount": 150.50,
  "metadata": { "zipCode": 12345, "notes": "New user" }
}
""";

const string inputB = """
{
  "CustomerId": "CUST-999",
  "SubscriptionStatus": "Active",
  "TotalAmount": 150.50,
  "metadata": { "zipCode": "12345-678", "notes": ["New user", "VIP"] }
}
""";

var processor = new WebhookProcessor(Console.WriteLine);

Console.WriteLine("Input A (standard)");
Print(processor.ProcessPayload(inputA));

Console.WriteLine();
Console.WriteLine("Input B (drifted)");
Print(processor.ProcessPayload(inputB));

static void Print(CustomerSubscription data)
{
    Console.WriteLine($"  CustomerId: {data.CustomerId}");
    Console.WriteLine($"  SubscriptionStatus: {data.SubscriptionStatus}");
    Console.WriteLine($"  TotalAmount: {data.TotalAmount}");
}
