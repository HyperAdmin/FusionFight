using UnityEngine;

public static class DamageColorMap
{
    public static Color GetColor(DamageType type)
    {
        return type switch
        {
            DamageType.Physical => Color.white,
            DamageType.Fire => new Color(1f, 0.4f, 0f),      
            DamageType.Poison => new Color(0.3f, 1f, 0.3f),  
            DamageType.Electric => new Color(1f, 1f, 0.2f),  
            _ => Color.white
        };
    }
}
