using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardCombinationDatabase", menuName = "Card System/Combination Database")]
public class CardCombinationDatabase : ScriptableObject
{
    [System.Serializable]
    public class CombinationRule
    {
        public string cardA;
        public string cardB;
        public string result;
        public int cost;
    }

    [Header("Same-Type Upgrades (e.g. Fire -> Fire V2)")]
    public List<CombinationRule> upgradeRules = new();

    [Header("Cross-Type Recipes (e.g. Fire + Water -> Steam)")]
    public List<CombinationRule> recipeRules = new();

    public CombinationRule GetCombination(string a, string b)
    {
        foreach (var rule in upgradeRules)
        {
            if (a == rule.cardA && b == rule.cardB)
                return rule;
        }

        foreach (var rule in recipeRules)
        {
            if ((a == rule.cardA && b == rule.cardB) || (a == rule.cardB && b == rule.cardA))
                return rule;
        }

        return null;
    }
}