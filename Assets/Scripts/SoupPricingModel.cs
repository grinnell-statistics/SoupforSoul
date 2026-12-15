using System.Collections.Generic;
using UnityEngine;

public class SoupPricingModel : MonoBehaviour
{
    // Standard restaurant markup multiplier (e.g., 2.2x ingredient cost = fair price)
    private const float FAIR_MARKUP = 2.2f;

    /// Calculates the fair market price based on the soup's ingredient cost.
    public static int GetFairPrice(int ingredientCost)
    {
        return Mathf.Max(1, Mathf.RoundToInt(ingredientCost * FAIR_MARKUP));
    }

    /// Returns a demand score from 0.0 (no one buys) to 1.5 (bargain rush).
    public static float GetDemandScore(int playerSetPrice, int soupCost)
    {
        float fairPrice = GetFairPrice(soupCost);
        float priceRatio = playerSetPrice / fairPrice;

        if (priceRatio <= 1.0f)
        {
            // Underpriced or fair: scales smoothly from 1.5 (at 0) to 1.0 (at fair price)
            return Mathf.Lerp(1.5f, 1.0f, priceRatio);
        }
        else if (priceRatio < 2.0f)
        {
            // Overpriced
            // remaining measures how close the price is to the 2x cutoff (ranges from 1.0 down to 0.0).
            float remaining = 2.0f - priceRatio;
            // for a sharp curve down
            return remaining * remaining;
        }
        else
        {
            // Exploitative price (e.g., $100): zero demand
            return 0f;
        }
    }

    /// Picks which soup to spawn using weighted random selection based on demand scores.
    /// Returns the index of the chosen soup, or -1 if no soups have demand > 0.
    // Picks a random soup based on its demand score (higher score = bigger chance to get picked).
    // Returns false if no soups have any demand at all.
    public static bool TryPickWeightedSoup(Dictionary<SoupType, float> demandScores, out SoupType chosenSoup)
    {
        chosenSoup = default;

        // Add up all the demand scores
        float totalWeight = 0f;
        foreach (float score in demandScores.Values)
        {
            totalWeight += score;
        }

        // If every soup has 0 demand, nobody wants to order anything
        if (totalWeight <= 0.001f) return false;

        // Pick a random number between 0 and the total score
        float roll = Random.Range(0f, totalWeight);
        float runningTotal = 0f;

        // Go through each soup and see which one the random number lands on
        foreach (var entry in demandScores)
        {
            runningTotal += entry.Value;
            if (roll <= runningTotal)
            {
                chosenSoup = entry.Key;
                return true;
            }
        }

        return false;
    }
}
