using System.Text.Json;
using TestBackgroundServices.Enums;
using TestBackgroundServices.Services;
using TestBackgroundServices.SynchronousProcesses;

namespace TestBackgroundServices.AsynchronousProcesses
{
    public class ProcessScheduler : IProcessScheduler
    {
        private readonly IBackgroundTaskQueue _queue;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public ProcessScheduler(IBackgroundTaskQueue queue, IServiceScopeFactory serviceProvider)
        {
            _queue = queue;
            _serviceScopeFactory = serviceProvider;
        }

        public async Task<int> ScheduleAsync<TPayload>(string processName, TPayload payload)
        {
           
            var payloadJson = JsonSerializer.Serialize(payload);

            await _queue.QueueBackgroundWorkItemAsync(async token =>
            {
                try
                {
                    var scope = _serviceScopeFactory.CreateScope();
                    var calcService = scope.ServiceProvider.GetRequiredService<IExplicitComputationLaunchService>();
                    var synchrome = scope.ServiceProvider.GetRequiredKeyedService<ISynchronousProcessService>(ProcessType.SynchronousRateLoad);
                    var deserialized = JsonSerializer.Deserialize<CalculationRequest>(payloadJson);

                    calcService.Execute(deserialized);
                }
                catch (Exception ex)
                {
                }
            });

            return 1;
        }
    }
}
