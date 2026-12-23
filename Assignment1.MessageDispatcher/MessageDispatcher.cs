using System.Threading.Channels;

namespace Assignment1;

// Workers never pull messages straight off the inbound queue. A single reader
// puts each message into that order's mailbox first, so Create always lands
// before Cancel for the same OrderId. Workers then pick OrderIds, not messages.
public sealed class MessageDispatcher
{
    private readonly Func<int, OrderMessage, Task> _handler;
    private readonly Action<string> _log;
    private readonly int _workerCount;

    public MessageDispatcher(
        Func<int, OrderMessage, Task> handler,
        Action<string> log,
        int workerCount = 3)
    {
        _handler = handler;
        _log = log;
        _workerCount = workerCount;
    }

    public async Task RunAsync(ChannelReader<OrderMessage> source)
    {
        var run = new DispatchRun();

        var tasks = new List<Task> { RouteAsync(run, source) };
        for (var workerId = 1; workerId <= _workerCount; workerId++)
        {
            var id = workerId;
            tasks.Add(WorkAsync(run, id));
        }

        await Task.WhenAll(tasks);
    }

    private async Task RouteAsync(DispatchRun run, ChannelReader<OrderMessage> source)
    {
        await foreach (var message in source.ReadAllAsync())
        {
            lock (run.Gate)
            {
                if (!run.Mailboxes.TryGetValue(message.OrderId, out var mailbox))
                {
                    mailbox = new Queue<OrderMessage>();
                    run.Mailboxes[message.OrderId] = mailbox;
                    run.Ready.Writer.TryWrite(message.OrderId);
                }

                mailbox.Enqueue(message);
            }
        }

        lock (run.Gate)
        {
            run.SourceDrained = true;
            CompleteIfIdle(run);
        }
    }

    private async Task WorkAsync(DispatchRun run, int workerId)
    {
        await foreach (var orderId in run.Ready.Reader.ReadAllAsync())
        {
            OrderMessage message;
            bool skip;

            lock (run.Gate)
            {
                message = run.Mailboxes[orderId].Dequeue();
                skip = run.FailedOrders.Contains(orderId);
            }

            if (skip)
            {
                _log($"Skip {message}: earlier event for this order failed");
            }
            else
            {
                try
                {
                    await _handler(workerId, message);
                }
                catch (Exception ex)
                {
                    // Later events for this order would hit the same legacy error.
                    _log($"Fail {message}: {ex.Message}");
                    skip = true;
                }
            }

            lock (run.Gate)
            {
                if (skip)
                {
                    run.FailedOrders.Add(orderId);
                }

                if (run.Mailboxes[orderId].Count > 0)
                {
                    run.Ready.Writer.TryWrite(orderId);
                }
                else
                {
                    run.Mailboxes.Remove(orderId);
                }

                CompleteIfIdle(run);
            }
        }
    }

    private static void CompleteIfIdle(DispatchRun run)
    {
        if (run.SourceDrained && run.Mailboxes.Count == 0)
        {
            run.Ready.Writer.TryComplete();
        }
    }

    private sealed class DispatchRun
    {
        public object Gate { get; } = new();
        public Dictionary<int, Queue<OrderMessage>> Mailboxes { get; } = new();
        public HashSet<int> FailedOrders { get; } = new();
        public Channel<int> Ready { get; } = Channel.CreateUnbounded<int>();
        public bool SourceDrained { get; set; }
    }
}
