namespace TestBackgroundServices.AsynchronousProcesses.Impl
{
    public class BackgroundWorker : BackgroundService
    {
        private readonly IBackgroundTaskQueue _taskQueue;
        private readonly IServiceProvider _serviceProvider;
        private readonly int _parallelism = 10;

        public BackgroundWorker(IBackgroundTaskQueue taskQueue, IServiceProvider serviceProvider)
        {
            _taskQueue = taskQueue;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var consumers = Enumerable.Range(0, _parallelism)
                .Select(_ => Task.Run(async () =>
                {
                    while (!stoppingToken.IsCancellationRequested)
                    {
                        var workItem = await _taskQueue.DequeueAsync(stoppingToken);
                        try
                        {
                            await workItem(stoppingToken);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Erreur job: {ex}");
                        }
                    }
                }, stoppingToken))
                .ToArray();

                await Task.WhenAll(consumers);
            }
        }
    }
}
