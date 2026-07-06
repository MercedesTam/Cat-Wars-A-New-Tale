using UnityEngine;

public abstract class UnitBase : MonoBehaviour
{
    [Header("Stats")]
    public string unitName = "Cat Unit";
    public int maxHealth = 100;
    public int currentHealth;
    public int attackDamage = 10;
    public float attackRange = 2f;
    public float attackCooldown = 1.5f;
    public FactionType faction;

    public GameObject healthBarPrefab;
    private HealthBar healthBarInstance;


    protected bool isDead = false;

    protected virtual void Start()
    {
        
        currentHealth = maxHealth;

        if (healthBarPrefab == null)
        {
            Debug.LogWarning($"{name}: HealthBarPrefab not assigned!", this);
            return;
        }

        GameObject hb = Instantiate(healthBarPrefab, transform.position + Vector3.up * 2f, Quaternion.identity);
        hb.transform.SetParent(transform);
        healthBarInstance = hb.GetComponentInChildren<HealthBar>();
        healthBarInstance.SetTarget(this);
    }


    public virtual void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0 && !isDead)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        isDead = true;
        // Optional: play animation or particle effect here
        StopAllCoroutines();
        Destroy(gameObject, 1f);
    }
    public bool IsDead => isDead;

}
