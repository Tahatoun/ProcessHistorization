using TestBackgroundServices.Enums;

namespace TestBackgroundServices.SynchronousProcesses
{
    public interface ISynchronousProcessService
    {
        Task<int> StartProcessAsync(ProcessType processName, string userId);
        Task UpdateProcessStatusAsync(int processId, string status, string? details = null);
    }

}
