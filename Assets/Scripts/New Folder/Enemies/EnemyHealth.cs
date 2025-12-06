using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hurtClip;
    public AudioClip deathClip;

    [Header("Stats")]
    public int maxHealth = 100;
    public int currentHealth;

    [Range(0f, 1f)]
    public float dodgeChance = 0.2f; 
    public bool isDead = false;

    [Header("Difficulty Settings")]
    public int difficultyRating = 1;

    [Header("Boss Settings")]
    public bool isBoss = false;

    private EnemyStatusController statusController;

    [System.Serializable]
    public class DamageOverTime
    {
        public int damagePerTurn;
        public int turnsRemaining;
    }

    void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;

        statusController = GetComponent<EnemyStatusController>();
        if (statusController == null)
        {
            statusController = gameObject.AddComponent<EnemyStatusController>();
            Debug.Log($"🧩 Added EnemyStatusController to {name} automatically.");
        }

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

    }


    void Update()
    {

    }

    public void TakeDamage(int amount, DamageType type = DamageType.Physical)
    {
        if (Random.value < dodgeChance)
        {
            Debug.Log("Enemy dodged the attack!");
            return;
        }

        if (audioSource != null && hurtClip != null)
            audioSource.PlayOneShot(hurtClip);

        currentHealth -= amount;
        Debug.Log("Enemy took " + amount + " damage. Remaining HP: " + currentHealth);
        DamagePopup.Create(transform.position, amount, type);

        if (currentHealth <= 0)
        {
            Die();
            BattleManager battleManager = FindObjectOfType<BattleManager>();
            if (battleManager != null)
            {
                battleManager.CheckBattleState();
            }
        }
    }


    public void Die()
    {
        if (deathClip != null)
        {
            AudioSource temp = new GameObject("EnemyDeathSFX").AddComponent<AudioSource>();
            temp.transform.position = transform.position;
            temp.spatialBlend = 0f;
            temp.clip = deathClip;
            temp.Play();
            Destroy(temp.gameObject, deathClip.length);
        }

        if (isDead) return;

        isDead = true;
        Debug.Log($"{name} has died.");
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        BattleManager bm = FindObjectOfType<BattleManager>();
        if (bm != null)
            bm.OnEnemyKilled();

        StartCoroutine(DelayedCleanup());
    }


    private IEnumerator DelayedCleanup()
    {
        yield return new WaitForSeconds(0.5f);

        Destroy(gameObject);
    }

    private readonly System.Collections.Generic.List<DamageOverTime> activeDots = new();

    public void ApplyDamageOverTime(int damagePerTurn, int turns)
    {
        activeDots.Add(new DamageOverTime { damagePerTurn = damagePerTurn, turnsRemaining = turns });
        Debug.Log($"{gameObject.name} is burning for {damagePerTurn} per turn for {turns} turns!");
    }

    public void ApplyTurnEffects()
    {
        Debug.Log("Suffering Some Effect");
        statusController?.ProcessTurnEffects();
    }
    public void DieSilently()
    {
        if (isDead) return;

        isDead = true;
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;

        var anim = GetComponent<Animator>();
        if (anim != null) anim.enabled = false;

        Debug.Log($"[EnemyHealth] {name} marked dead silently (for load).");
    }


    public bool IsAlive()
    {
        return !isDead;
    }

    [System.Obsolete]
    void OnMouseDown()
    {
        if (CardTargetingManager.Instance != null && CardTargetingManager.Instance.IsTargeting())
        {
            CardTargetingManager.Instance.SelectEnemy(this);
        }
    }
    private SpriteRenderer sr;
    private Color baseColor;

    public void Highlight(bool on)
    {
        if (sr == null) return;
        sr.color = on ? Color.red : baseColor;
    }

}
