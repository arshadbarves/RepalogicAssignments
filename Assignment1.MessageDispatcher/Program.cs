using System.Diagnostics;
using System.Threading.Channels;
using Assignment1;

OrderMessage[] batch =
[
    new(1, OrderEvent.Create),
    new(2, OrderEvent.Create),
    new(1, OrderEvent.Cancel),
    new(3, OrderEvent.Create),
    new(2, OrderEvent.Update)
];

var queue = Channel.CreateUnbounded<OrderMessage>();
foreach (var message in batch)
{
    queue.Writer.TryWrite(message);
}

queue.Writer.Complete();

var clock = Stopwatch.StartNew();
void Log(string text) => Console.WriteLine($"[{clock.ElapsedMilliseconds,5} ms] {text}");

var legacy = new LegacyInventorySystem();
var dispatcher = new MessageDispatcher(
    async (worker, message) =>
    {
        Log($"W{worker} START {message}");
        await legacy.ApplyAsync(message);
        Log($"W{worker} END   {message}");
    },
    Log);

Console.WriteLine("Assignment batch");
await dispatcher.RunAsync(queue.Reader);
Console.WriteLine("Done.");
