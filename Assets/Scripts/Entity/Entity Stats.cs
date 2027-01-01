using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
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
    public float DealDamage(float damage, bool ignoreDefense = false)
    {
        if (!IsAlive() || damage <= 0f) return 0f;

        float final;
        if (ignoreDefense)
        {
            final = damage;                                  // DoT: дробный, броню игнорирует
        }
        else
        {
            final = Mathf.Max(damage * 0.15f, damage - defense.Result);
            final = Mathf.Max(1, Mathf.CeilToInt(final));     // физика: целое, минимум 1
        }

        float taken = Mathf.Min(absorb, final);
        if (taken > 0f) absorb -= taken;

        float before = health;
        health -= final - taken;

        if (health <= 0f)
        {
            effects.NotifyHostDeath();
            onHealthZero.Invoke();
        }
        return final - taken;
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
    float _absorbGranted = 0;
    public void AbsorbGrant(float amount)
    {
        if (amount <= 0) return;
        _absorbGranted += amount;
        absorb += amount;
    }
    public void AbsorbRevoke(float amount)
    {
        if (amount <= 0) return;
        _absorbGranted = Mathf.Max(0f, _absorbGranted - amount);
        absorb = Mathf.Min(absorb, _absorbGranted);
        absorbMax = Mathf.Min(absorbMax, _absorbGranted);
    }
    #endregion
    public void HandleRegeneration()
    {
        health += healthRegen * Time.deltaTime;
        mana += manaRegen * Time.deltaTime;
    }
    #endregion
    //
    public readonly List<WeaponProc> weaponProcs = new List<WeaponProc>();
    [System.NonSerialized] public StatusEffectContainer effects = new StatusEffectContainer();
    // Attack, Def, Speed, Dex, Vit, Wisdom
    [System.NonSerialized] public EntityModifiedStat attacksPerSecond = new EntityModifiedStat(1);
    [System.NonSerialized] public EntityModifiedStat defense = new EntityModifiedStat(0);
    [System.NonSerialized] public EntityModifiedStat moveSpeed = new EntityModifiedStat(1);
}
