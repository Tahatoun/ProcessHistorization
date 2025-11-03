using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TestBackgroundServices.SynchronousProcesses.impl;
using TestBackgroundServices.Enums;
using TestBackgroundServices.SynchronousProcesses;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace TestBackgroundServices.AsynchronousProcesses.Impl
{
    public class AsynchronousProcessAttribute : ActionFilterAttribute
    {
        private readonly ProcessType _processName;

        public AsynchronousProcessAttribute(ProcessType processName)
        {
            _processName = processName;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var processService = context.HttpContext.RequestServices.GetRequiredKeyedService<ISynchronousProcessService>(ProcessType.SynchronousRateLoad);
            var queue = context.HttpContext.RequestServices.GetRequiredService<IBackgroundTaskQueue>();
            var userId = context.HttpContext.User.Identity?.Name ?? "anonymous";

            // créer le process en statut "Scheduled"
            int processId = await processService.StartProcessAsync(_processName, userId);
            await processService.UpdateProcessStatusAsync(processId, "Scheduled");

            // lire les paramètres envoyés dans la requête
            var parameters = context.ActionArguments;
            string? payload = JsonSerializer.Serialize(parameters);
            var actionDelegate = next; // C’est ici que réside la vraie exécution métier

            var args = context.ActionArguments; // ex: ton body JSON, etc.
            var controllerType = context.Controller.GetType();
            var methodName = ((ControllerActionDescriptor)context.ActionDescriptor).ActionName;

            // Planifier l’exécution réelle en arrière-plan
            await queue.QueueBackgroundWorkItemAsync(async token =>
            {
            

                try
                {
                    await Task.Delay(5000);
                    Console.WriteLine("I am asynchronous");
                }
                catch (Exception ex)
                {
                }
            });

            // Réponse immédiate
            context.Result = new OkObjectResult(new
            {
                message = "Process scheduled",
                processId
            });
        }
    }
}
