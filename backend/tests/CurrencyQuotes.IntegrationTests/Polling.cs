namespace CurrencyQuotes.IntegrationTests;

internal static class Polling
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(50);

    public static async Task UntilAsync(Func<Task<bool>> isSatisfiedAsync, CancellationToken cancellationToken)
    {
        while (!await isSatisfiedAsync())
        {
            await Task.Delay(Interval, cancellationToken);
        }
    }
}
