using System.Collections;
using UnityEngine;

public class EnemyPoison : MonoBehaviour
{
    private int poisonDamage;
    private int turnsRemaining;
    private EnemyHealth enemyHealth;

    void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    public void ApplyPoison(int damagePerTurn, int turns)
    {
        poisonDamage = damagePerTurn;
        turnsRemaining = turns;
        StartCoroutine(PoisonRoutine());
    }

    private IEnumerator PoisonRoutine()
    {
        while (turnsRemaining > 0)
        {
            yield return new WaitForSeconds(1.0f);
            if (enemyHealth != null)
                enemyHealth.TakeDamage(poisonDamage);

            turnsRemaining--;
        }

        Debug.Log($"{gameObject.name} poison wore off.");
    }
}
