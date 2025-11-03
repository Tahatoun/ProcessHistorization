using Microsoft.AspNetCore.Mvc.Filters;
using TestBackgroundServices.Enums;

namespace TestBackgroundServices.SynchronousProcesses.impl
{
    public class SynchronousProcessAttribute : ActionFilterAttribute
    {
        private readonly ProcessType _processName;
        public SynchronousProcessAttribute(ProcessType processName)
        {
            _processName = processName;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var processService = context.HttpContext.RequestServices.GetRequiredKeyedService<ISynchronousProcessService>(_processName);
            var userId = context.HttpContext.User.Identity?.Name ?? "anonymous";

            int processId = await processService.StartProcessAsync(_processName, userId);

            try
            {
                var result = await next(); // Exécution du vrai endpoint
                await processService.UpdateProcessStatusAsync(processId, "Done");
            }
            catch (Exception ex)
            {
                await processService.UpdateProcessStatusAsync(processId, "Failed", ex.Message);
                throw;
            }
        }
    }
}
