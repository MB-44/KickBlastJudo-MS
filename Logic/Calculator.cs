using KickBlastJudo.Data;
using KickBlastJudo.Models;
using System.Diagnostics;
using System.Linq;

namespace KickBlastJudo.Logic
{
    public class Calculator
    {
        private DatabaseManager _dbManager = new DatabaseManager();

        public CostBreakdown CalculateTrainingCosts(Athlete athlete)
        {
            var stopwatch = Stopwatch.StartNew();
            Debug.WriteLine($"[CalculateTrainingCosts] Starting for athlete {athlete.Name} at {DateTime.Now}");

            var prices = _dbManager.GetPrices();
            var costs = new CostBreakdown();

            switch (athlete.TrainingPlan)
            {
                case "Beginner":
                    costs.TrainingCost = prices.BeginnerWeeklyFee * prices.WeeksPerMonth;
                    Debug.WriteLine($"[CalculateTrainingCosts] Beginner training cost: ${costs.TrainingCost}");
                    break;
                case "Intermediate":
                    costs.TrainingCost = prices.IntermediateWeeklyFee * prices.WeeksPerMonth;
                    Debug.WriteLine($"[CalculateTrainingCosts] Intermediate training cost: ${costs.TrainingCost}");
                    break;
                case "Elite":
                    costs.TrainingCost = prices.EliteWeeklyFee * prices.WeeksPerMonth;
                    Debug.WriteLine($"[CalculateTrainingCosts] Elite training cost: ${costs.TrainingCost}");
                    break;
                default:
                    Debug.WriteLine($"[CalculateTrainingCosts] Invalid training plan: {athlete.TrainingPlan}");
                    costs.TrainingCost = 0;
                    break;
            }

            costs.CoachingCost = athlete.PrivateCoachingHours * prices.PrivateCoachingHourlyRate * prices.WeeksPerMonth;
            costs.CompetitionCost = athlete.CompetitionsThisMonth * prices.CompetitionEntryFee;
            costs.TotalCost = costs.TrainingCost + costs.CoachingCost + costs.CompetitionCost;

            Debug.WriteLine($"[CalculateTrainingCosts] Final costs - Training: ${costs.TrainingCost}, Coaching: ${costs.CoachingCost}, Competition: ${costs.CompetitionCost}, Total: ${costs.TotalCost}");
            stopwatch.Stop();
            Debug.WriteLine($"[CalculateTrainingCosts] Completed in {stopwatch.ElapsedMilliseconds}ms");

            return costs;
        }




        public string CheckWeightCategory(Athlete athlete)
        {
            if (athlete.CurrentWeight <= 0)
            {
                Debug.WriteLine($"[CheckWeightCategory] Invalid weight for {athlete.Name}: {athlete.CurrentWeight}");
                return "Invalid weight: Must be greater than 0";
            }

            var category = GetWeightCategories().FirstOrDefault(c =>
                string.Equals(c.CategoryName, athlete.CompetitionCategory, StringComparison.OrdinalIgnoreCase));
            if (category == null)
            {
                Debug.WriteLine($"[CheckWeightCategory] Category not found for {athlete.Name}: {athlete.CompetitionCategory}");
                return $"Invalid competition category: {athlete.CompetitionCategory}";
            }

            Debug.WriteLine($"[CheckWeightCategory] Checking {athlete.Name} ({athlete.CurrentWeight}kg) in {category.CategoryName}");

            if (category.CategoryName == "Heavyweight")
            {
                Debug.WriteLine($"[CheckWeightCategory] {athlete.Name} within Heavyweight (over {category.LowerLimit:F1}kg)");
                return $"Within {category.CategoryName} (over {category.LowerLimit:F1}kg)";
            }
            else if (athlete.CurrentWeight < category.LowerLimit)
            {
                var under = category.LowerLimit - athlete.CurrentWeight;
                Debug.WriteLine($"[CheckWeightCategory] {athlete.Name} under {category.CategoryName} by {under:F1}kg");
                return $"Under {category.CategoryName} limit by {under:F1}kg (range: {category.LowerLimit:F1}–{category.UpperLimit:F1}kg)";
            }
            else if (athlete.CurrentWeight <= category.UpperLimit)
            {
                Debug.WriteLine($"[CheckWeightCategory] {athlete.Name} within {category.CategoryName} limit");
                return $"Within {category.CategoryName} (range: {category.LowerLimit:F1}–{category.UpperLimit:F1}kg)";
            }
            else
            {
                var over = athlete.CurrentWeight - category.UpperLimit;
                Debug.WriteLine($"[CheckWeightCategory] {athlete.Name} over {category.CategoryName} by {over:F1}kg");
                return $"Over {category.CategoryName} limit by {over:F1}kg (range: {category.LowerLimit:F1}–{category.UpperLimit:F1}kg)";
            }
        }
    


        private List<WeightCategory> GetWeightCategories()
        {
            return new List<WeightCategory>
            {
                new WeightCategory { CategoryName = "Flyweight", LowerLimit = 0, UpperLimit = 66 },
                new WeightCategory { CategoryName = "Lightweight", LowerLimit = 66, UpperLimit = 73 },
                new WeightCategory { CategoryName = "Light-Middleweight", LowerLimit = 73, UpperLimit = 81 },
                new WeightCategory { CategoryName = "Middleweight", LowerLimit = 81, UpperLimit = 90 },
                new WeightCategory { CategoryName = "Light-Heavyweight", LowerLimit = 90, UpperLimit = 100 },
                new WeightCategory { CategoryName = "Heavyweight", LowerLimit = 100, UpperLimit = 999 }
            };
        }
    }
}


