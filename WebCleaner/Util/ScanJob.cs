// Copyright (c) 2026 LanDen Labs - Dennis Lang

namespace WebCleanerNS;

/// <summary>
/// A background job that runs once at a time and can be aborted. Used on the UI thread.
/// </summary>
internal sealed class ScanJob(string name)
{
    private CancellationTokenSource? _cancellation;

    public string Name { get; } = name;
    public bool IsRunning => _cancellation is not null;

    public void Abort() => _cancellation?.Cancel();

    /// <summary>Returns false when the job was aborted. Other failures are thrown.</summary>
    public async Task<bool> RunAsync(Func<CancellationToken, Task> work)
    {
        if (IsRunning)
            throw new InvalidOperationException($"{Name} is already running.");
        using CancellationTokenSource cancellation = new();
        _cancellation = cancellation;
        try
        {
            await work(cancellation.Token);
            return true;
        }
        catch (Exception) when (cancellation.IsCancellationRequested)
        {
            return false;       // also covers connections that fail because they were closed by the abort
        }
        finally
        {
            _cancellation = null;
        }
    }
}
