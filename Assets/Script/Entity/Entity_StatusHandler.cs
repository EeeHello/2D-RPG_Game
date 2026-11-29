using System.Collections;
using UnityEngine;

public class Entity_StatusHandler : MonoBehaviour
{
    private Entity entity;
    private Entity_Stats entityStats;
    private Entity_VFX entityVFX;
    private Entity_Health entityHealth;

    private ElementType currentEffect = ElementType.None;

    [Header("Visual Root details")]
    [SerializeField] private GameObject visualRoot;
    [SerializeField] private CapsuleCollider2D col;


    [Header("Electrify effect details")]
    [SerializeField] private GameObject lightningStrikeVfx;
    [SerializeField] private GameObject shockVfx;
    [SerializeField] private float currentCharge;
    [SerializeField] private float maxCharge = 1f;
    private Coroutine electrifyCo;

    private void Awake()
    {
        entity = GetComponent<Entity>();
        entityHealth = GetComponent<Entity_Health>();
        entityStats = GetComponent<Entity_Stats>();
        entityVFX = GetComponent<Entity_VFX>();

        col = GetComponent<CapsuleCollider2D>();
    }

    public void ApplyChillEffect(float duration, float slowMultiplier)
    {
        float iceRES = entityStats.GetElementalRES(ElementType.Ice);
        float finalDuration = duration * (1 - iceRES);

        StartCoroutine(ChillEffectCo(finalDuration, slowMultiplier));
    }

    private IEnumerator ChillEffectCo(float duration, float slowMultiplier)
    {
        entity.SlowEntity(duration, slowMultiplier);
        currentEffect = ElementType.Ice; // Apply VFX
        entityVFX.PlayOnStatusVfx(duration, ElementType.Ice);

        yield return new WaitForSeconds(duration);

        currentEffect = ElementType.None; // Stop VFX
    }

    public void ApplyBurnEffect(float duration, float fireDMG)
    {
        float fireRES = entityStats.GetElementalRES(ElementType.Fire);
        float finalBurnDMG = fireDMG * (1 - fireRES);

        StartCoroutine(BurnEffectCo(duration, finalBurnDMG));
    }

    private IEnumerator BurnEffectCo(float duration, float totalDMG)
    {

        currentEffect = ElementType.Fire; // Apply VFX
        entityVFX.PlayOnStatusVfx(duration, ElementType.Fire);

        int ticksPerSecond = 2;
        int tickCount = Mathf.RoundToInt(ticksPerSecond * duration);

        float damagePerTick = totalDMG / tickCount;
        float tickInterval = 1f / ticksPerSecond;

        for (int i = 0; i < tickCount; i++)
        {
            // reduce HP
            entityHealth.ReduceHealth(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
        }

        currentEffect = ElementType.None; // Stop VFX
    }

    public void ApplyElectrifyEffect(float duration, float damage, float charge, float slowMultiplier)
    {
        float lightningRES = entityStats.GetElementalRES(ElementType.Lightning);
        float finalChargeRate = charge * (1 - lightningRES);

        currentCharge = currentCharge + finalChargeRate;

        // Build up charge of ELECTRICITY
        // Max charge = Lightning strike        
        if (currentCharge >= maxCharge)
        {
            TriggerLightningStrike(damage);
            StopElectrifyEffect();

            entity.SlowEntity(duration, slowMultiplier);
            // TriggerShockState

            return;
        }

        if (electrifyCo != null)
        {
            StopCoroutine(electrifyCo);
        }

        electrifyCo = StartCoroutine(ElectrifyEffectCo(duration, slowMultiplier));
    }

    private void StopElectrifyEffect()
    {
        currentEffect = ElementType.None;
        currentCharge = 0;

        entityVFX.StopAllVfx();
    }

    private void TriggerLightningStrike(float damage)
    {
        Vector2 pos = col.bounds.center;
        GameObject strike = Instantiate(lightningStrikeVfx, pos, Quaternion.identity, transform);

        //Instantiate(lightningStrikeVfx, visualRoot.transform.position, Quaternion.identity);
        //entityHealth.ReduceHp(damage);

        TriggerShock();
    }
    private void TriggerShock()
    {
        Vector2 pos = col.bounds.center;
        GameObject shock = Instantiate(shockVfx, pos, Quaternion.identity, transform);
    }


    private IEnumerator ElectrifyEffectCo(float duration, float slowMultiplier)
    {
        currentEffect = ElementType.Lightning; // Apply VFX
        entityVFX.PlayOnStatusVfx(duration, ElementType.Lightning);

        yield return new WaitForSeconds(duration);
        StopElectrifyEffect();
    }

    public bool CanBeApplied(ElementType element)
    {
        if (element == ElementType.Lightning && currentEffect == ElementType.Lightning)
            return true;

        return currentEffect == ElementType.None;
    }
}
