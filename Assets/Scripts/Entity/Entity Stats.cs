using UnityEngine;
using UnityEngine.Events;

public class EntityStats : MonoBehaviour
{
    public IPhysUnit host;
    //
    #region Resources
    #region Health
    public readonly UnityEvent onHealthChanged = new UnityEvent();
    public readonly UnityEvent onHealthZero = new UnityEvent();
    public readonly UnityEvent onHealthMaxChanged = new UnityEvent();
    public readonly UnityEvent onHealthRegenChanged = new UnityEvent();

    public float healthRegen
    {
        get => _healthRegen;
        set
        {
            if (Mathf.Approximately(_healthRegen, value)) return;
            _healthRegen = value;
            onHealthRegenChanged.Invoke();
        }
    }
    private float _healthRegen;
    protected float _health = 5;
    protected float _healthMax = 5;
    public float health
    {
        get => _health;
        set
        {
            value = Mathf.Clamp(value, 0, healthMax);
            if (value != health)
            {
                _health = value;
                onHealthChanged.Invoke();
            }
        }
    }
    public float healthMax
    {
        get => _healthMax;
        set
        {
            if (value != healthMax)
            {
                _healthMax = value;
                onHealthMaxChanged.Invoke();
            }
        }
    }
    public bool IsAlive() => health > 0;
    public void DealDamage(float damage)
    {
        health -= damage;
        if (health == 0)
        {
            onHealthZero.Invoke();
        }
    }
    #endregion

    #region Mana
    public float manaRegen
    {
        get => _manaRegen;
        set
        {
            if (Mathf.Approximately(_manaRegen, value)) return;
            _manaRegen = value;
            onManaRegenChanged.Invoke();
        }
    }
    private float _manaRegen;

    private float _mana = 0;
    private float _manaMax = 0;
    public float mana
    {
        get => _mana;
        set
        {
            float clampedValue = Mathf.Clamp(value, 0f, manaMax);
            if (!Mathf.Approximately(_mana, clampedValue))
            {
                _mana = clampedValue;
                onManaChanged.Invoke();
            }
        }
    }
    public float manaMax
    {
        get => _manaMax;
        set
        {
            if (Mathf.Approximately(_manaMax, value)) return;

            _manaMax = value;
            onManaMaxChanged.Invoke();
            mana = Mathf.Min(mana, _manaMax);
        }
    }   
    public readonly UnityEvent onManaChanged = new UnityEvent();
    public readonly UnityEvent onManaMaxChanged = new UnityEvent();
    public readonly UnityEvent onManaRegenChanged = new UnityEvent();
    #endregion
    #region Absorb
    public readonly UnityEvent onAbsorbChange = new UnityEvent();
    float _absorb = 0;
    public float absorb
    {
        get => _absorb;
        set
        {
            if (value == absorb) return;
            _absorb = Mathf.Max(value, 0);
            absorbMax = Mathf.Max(absorbMax, absorb);
            onAbsorbChange.Invoke();
        }
    }
    float _absorbMax = 0;
    public float absorbMax
    {
        get => _absorbMax;
        set
        {
            if (value == absorbMax) return;
            _absorbMax = value;
            onAbsorbChange.Invoke();
        }
    }
    public void AbsorbClearValue(float value)
    {
        float diff = absorbMax - absorb;
        if (diff > 0)
        {
            value -= diff;
            absorbMax -= diff;
        }
        absorb -= value;
        absorbMax -= value;
    }
    #endregion
    public void HandleRegeneration()
    {
        health += healthRegen * Time.deltaTime;
        mana += manaRegen * Time.deltaTime;
    }
    #endregion
    //
    [System.NonSerialized] public StatusEffectContainer effects = new StatusEffectContainer();
    // Attack, Def, Speed, Dex, Vit, Wisdom
    [System.NonSerialized] public EntityModifiedStat attacksPerSecond = new EntityModifiedStat(1);
    [System.NonSerialized] public EntityModifiedStat defense = new EntityModifiedStat(0);
    [System.NonSerialized] public EntityModifiedStat moveSpeed = new EntityModifiedStat(1);
}
