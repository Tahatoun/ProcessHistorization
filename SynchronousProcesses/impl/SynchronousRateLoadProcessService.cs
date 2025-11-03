using System;
using TestBackgroundServices.Entities;
using TestBackgroundServices.Enums;

namespace TestBackgroundServices.SynchronousProcesses.impl
{
    public class SynchronousRateLoadProcessService : ISynchronousProcessService
    {
        //Peut être utiliser le même et c'est le repository qui change via un requiredService
        public SynchronousRateLoadProcessService()
        {
        }

        public async Task<int> StartProcessAsync(ProcessType processName, string userId)
        {
            var process = new ProcessEntity
            {
                Name = processName.ToString(),
                Status = "Running",
                StartDate = DateTime.UtcNow,
                UserId = userId
            };
            //_context.Processes.Add(process);
            Console.WriteLine($"Adding new rate load process with Id: {process.Id}");
            return process.Id;
        }

        public async Task UpdateProcessStatusAsync(int processId, string status, string? details = null)
        {
            //var process = await _context.Processes.FindAsync(processId);

            var retrivedProcess = new ProcessEntity
            {
                Name = "processName",
                Status = "Running",
                StartDate = DateTime.UtcNow,
                UserId = "userId"
            };
            if (retrivedProcess == null) return;

            retrivedProcess.Status = status;
            retrivedProcess.EndDate = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(details))
                retrivedProcess.Details = details;

            //await _context.SaveChangesAsync();
        }
    }


}
