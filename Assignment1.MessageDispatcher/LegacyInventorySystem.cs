using System.Collections.Concurrent;

namespace Assignment1;

// Fake inventory API. 100-500 ms per call. Update/Cancel fail if Create never landed.
public sealed class LegacyInventorySystem
{
    private readonly ConcurrentDictionary<int, bool> _orders = new();

    public async Task ApplyAsync(OrderMessage message)
    {
        await Task.Delay(Random.Shared.Next(100, 501));

        switch (message.Event)
        {
            case OrderEvent.Create:
                _orders.TryAdd(message.OrderId, true);
                break;

            case OrderEvent.Update when _orders.ContainsKey(message.OrderId):
                break;

            case OrderEvent.Cancel when _orders.TryRemove(message.OrderId, out _):
                break;

            default:
                throw new InvalidOperationException($"Order {message.OrderId} does not exist");
        }
    }
}
