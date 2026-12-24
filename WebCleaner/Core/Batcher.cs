// Copyright (c) 2026 LanDen Labs - Dennis Lang

using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace WebCleanerNS.Core;

/// <summary>
/// Runs a producer on the thread pool and hands its items to the consumer in batches, so that a scan never
/// touches the UI and the UI updates a few times per second whatever the speed of the scan.
/// </summary>
public static class Batcher
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(150);

    public static async IAsyncEnumerable<IReadOnlyList<T>> RunAsync<T>(
        Func<ChannelWriter<T>, CancellationToken, Task> producer,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        Channel<T> channel = Channel.CreateUnbounded<T>(new UnboundedChannelOptions { SingleReader = true });
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        CancellationToken stopToken = stop.Token;

        Task worker = Task.Run(async () =>
        {
            try
            {
                await producer(channel.Writer, stopToken).ConfigureAwait(false);
                channel.Writer.Complete();
            }
            catch (Exception ex)
            {
                channel.Writer.Complete(ex);    // rethrown by the reader, after the items found so far
            }
        }, CancellationToken.None);

        try
        {
            while (await channel.Reader.WaitToReadAsync(CancellationToken.None))
            {
                List<T> batch = [];
                while (channel.Reader.TryRead(out T? item))
                    batch.Add(item);
                yield return batch;
                await Task.Delay(Interval, CancellationToken.None);
            }
        }
        finally
        {
            stop.Cancel();      // the consumer may have stopped early
            await worker;
        }
    }
}
