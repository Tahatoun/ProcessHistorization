namespace TestBackgroundServices.Services
{
    public interface IImplicitComputationLaunchService
    {
        public void Execute();
    }
    public class ImplicitComputationLaunchService
    {
        private CalculationRequest _calculationRequest;
        public ImplicitComputationLaunchService(CalculationRequest calculationRequest)
        {
            _calculationRequest = calculationRequest;
        }
        public void Execute()
        {
            Thread.Sleep(10000);
            Console.WriteLine($"Asynchronosly {_calculationRequest.ModelId}:{_calculationRequest.Currency}");
        }
    }
}
