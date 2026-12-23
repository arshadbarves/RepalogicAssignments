# Repalogic assignments

.NET 10, no extra packages.

```powershell
dotnet run --project Assignment1.MessageDispatcher
dotnet run --project Assignment2.WebhookProcessor
```

## Assignment 1

The problem is 3 workers pulling from the same queue. Create and Cancel for order 1 can get picked up together, and Cancel can finish first. Putting a lock around each order after dequeue is still racy, because the Cancel worker can take the lock first.

What I did instead: one loop reads the queue in order and drops each message into a mailbox for that OrderId. Workers don't take messages off the main queue. They take an OrderId, handle one message, then put the order back if more work is waiting. Different orders still run at the same time.

If Create fails I skip the rest of that order. Cancel would just fail in the legacy system anyway. Other orders keep going.

## Assignment 2

`JsonSerializer.Deserialize` on the whole payload falls over when zipCode or notes change type, and then we lose the customer fields too.

I parse with `JsonDocument`, read CustomerId, SubscriptionStatus and TotalAmount from the root, then try to read metadata on its own. If metadata looks wrong I still return the customer data and log the raw JSON of that node.
