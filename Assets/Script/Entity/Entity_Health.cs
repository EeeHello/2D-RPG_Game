using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour, IDamageable
{
    private Slider healthBar;
    private Entity_VFX entityVFX;
    private Entity entity;
    private Entity_Stats entityStats;

    [SerializeField] protected float currentHealth;
    [SerializeField] protected bool isDead;
    [Header("Health Regen")]
    [SerializeField] private float regenInterval = 1;
    [SerializeField] private bool canRegenerateHealth = true;

    [Header("On Damage Knockback")]
    [SerializeField] private Vector2 knockBackPower = new Vector2(1.5f, 2.5f);
    [SerializeField] private Vector2 heavyKnockBackPower = new Vector2(7f, 7f);
    [SerializeField] private float knockBackDuration = 0.2f;
    [SerializeField] private float heavyKnockBackDuration = 0.5f;
    [Header("On Heavy Damage")]
    [SerializeField] private float heavyDmgThreshold = 0.3f; // percentage of HP you should lose to consider dmg as heavy

    protected virtual void Awake()
    {
        entity = GetComponent<Entity>();
        entityVFX = GetComponent<Entity_VFX>();
        entityStats = GetComponent<Entity_Stats>(); 
        healthBar = GetComponentInChildren<Slider>();

        currentHealth = entityStats.GetMaxHealth();
        UpdateHealthBar();

        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }

    public virtual bool TakeDamage(float dmg, float elementalDMG, ElementType element, Transform dmgDealer)
    {
        if (isDead)
        {
            return false;
        }

        if (AttackEvaded())
        {
            Debug.Log($"{gameObject.name} evaded the attack!");
            return false;
        }

        Entity_Stats dmgDealerStats = dmgDealer.GetComponent<Entity_Stats>();
        float armorReduction = dmgDealerStats != null ? dmgDealerStats.GetArmorReduction() : 0;

        float mitigation = entityStats.GetArmorMitigation(armorReduction);
        float physicalDamageTaken = dmg * (1f - mitigation);

        float resistance = entityStats.GetElementalRES(element);
        float elementalDamageTaken = elementalDMG * (1f - resistance);

        TakeKnockback(dmgDealer, physicalDamageTaken);
        ReduceHealth(physicalDamageTaken + elementalDamageTaken);

        return true;
    }

    private bool AttackEvaded() => Random.Range(0, 100) < entityStats.GetEvasion();

    private void RegenerateHealth()
    {
        if (!canRegenerateHealth)
        {
            return;
        }

        float regenAmount = entityStats.resource.healthRegen.GetValue();
        IncreaseHealth(regenAmount);
    }

    public void IncreaseHealth(float healAmount)
    {
        if (isDead)
        {
            return;
        }

        float newHealth = currentHealth + healAmount;
        float maxHealth = entityStats.GetMaxHealth();

        currentHealth = Mathf.Min(newHealth, maxHealth);
        UpdateHealthBar();
    }

    public void ReduceHealth(float dmg)
    {
        entityVFX?.PlayOnDamageVfx();
        currentHealth = currentHealth - dmg;
        UpdateHealthBar();

        if (currentHealth <= 0.01f)
        {
            currentHealth = 0f;
            Die();
        }
    }

    private void Die()
    {
        isDead = true;
        entity.EntityDeath();

    }

    //private void UpdateHPBar() => healthBar.value = currentHp / maxHp; 

    private void UpdateHealthBar()
    {
        if (healthBar == null)
        {
            return;
        }

        healthBar.value = currentHealth / entityStats.GetMaxHealth();
    }

    private void TakeKnockback(Transform dmgDealer, float finalDMG)
    {
        Vector2 knockback = CalculateKnockback(finalDMG, dmgDealer);
        float duration = calculateDuration(finalDMG);

        entity?.ReceiveKnockBack(knockback, duration);
    }

    private Vector2 CalculateKnockback(float dmg, Transform dmgDealer)
    {
        int direction = transform.position.x > dmgDealer.position.x ? 1 : -1;
        Vector2 knockback = IsHeavyDamage(dmg) ? heavyKnockBackPower : knockBackPower;

        knockback.x = knockback.x * direction;

        return knockback;
    }

    private float calculateDuration(float dmg) => IsHeavyDamage(dmg) ? heavyKnockBackDuration : knockBackDuration;
    private bool IsHeavyDamage(float dmg) => dmg / entityStats.GetMaxHealth() > heavyDmgThreshold;
}
