using System.Text.Json.Serialization;

namespace TestBackgroundServices.Services
{
    public interface IExplicitComputationLaunchService
    {
        public void Execute(CalculationRequest _calculationRequest);
    }
    public class ExplicitComputationLaunchService: IExplicitComputationLaunchService
    {
        public ExplicitComputationLaunchService()
        {
        }
        public void Execute(CalculationRequest _calculationRequest)
        {
            Thread.Sleep(10000);

            Console.WriteLine($"Asynchronosly {_calculationRequest.ModelId}:{_calculationRequest.Currency}");
        }
    }
    public class CalculationRequest
    {
        /// <summary>
        /// Identifiant unique du modèle ou du scénario à calculer
        /// </summary>
        public string ModelId { get; set; } = default!;

        /// <summary>
        /// Liste des paramètres numériques pour le calcul
        /// </summary>
        public Dictionary<string, decimal> Parameters { get; set; } = new();

        /// <summary>
        /// Devise du calcul, si applicable
        /// </summary>
        public string Currency { get; set; } = "EUR";

        /// <summary>
        /// Date à laquelle le calcul doit être évalué
        /// </summary>
        public DateTime CalculationDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Optionnel : priorité du calcul
        /// </summary>
        public int Priority { get; set; } = 0;

        /// <summary>
        /// Optionnel : commentaire ou description
        /// </summary>
        public string? Notes { get; set; }
    }
}
