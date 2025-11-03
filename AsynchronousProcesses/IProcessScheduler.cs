namespace TestBackgroundServices.AsynchronousProcesses
{
    public interface IProcessScheduler
    {
        Task<int> ScheduleAsync<TPayload>(string processName, TPayload payload);
    }
}
