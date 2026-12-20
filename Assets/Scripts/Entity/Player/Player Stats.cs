using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : EntityStats
{
    #region Singleton
    public static PlayerStats Instance { get; private set; }
    #endregion

    #region Debug
    [Header("Debug")]
    public int statIdDebug = 0;
    public bool debugControlStat = false;
    public bool debugControlDebuff = false;
    public string statusEffectId;
    public PlayerStat GetCurrentStat() => stats[statIdDebug];
    private void DebugCurrentStat()
    {
        Debug.Log($"Current Stat: {GetCurrentStat()} [{statIdDebug}]");
    }

    void DebugControlStats()
    {
        if (!debugControlStat) return;

        if (Input.GetKeyDown(KeyCode.C))
        {
            statIdDebug = (int)Mathf.Repeat(statIdDebug - 1, stats.Length);
            DebugCurrentStat();
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            statIdDebug = (int)Mathf.Repeat(statIdDebug + 1, stats.Length);
            DebugCurrentStat();
        }

        if (Input.GetKeyDown(KeyCode.Z))
        {
            GetCurrentStat().current++;
        }
        if (Input.GetKeyDown(KeyCode.X)) GetCurrentStat().current--;
    }
    void DebugControlDebuff()
    {
        if (!debugControlDebuff) return;
        if (Input.GetKeyDown(KeyCode.Z)) effects.Add(statusEffectId);
    }
    #endregion

    #region Stats

    [Header("Base Stats")]
    public PlayerStat[] stats;
    public PlayerStatAttack statAttack;
    public PlayerStatDefense statDefense;
    public PlayerStatSpeed statSpeed;
    public PlayerStatDexterity statDexterity;
    public PlayerStatVitality statVitality;
    public PlayerStatWisdom statWisdom;

    [Header("Equipment")]
    public PlayerWeaponContainer weapon = new PlayerWeaponContainer();
    public PlayerSkillContainer skill = new PlayerSkillContainer();
    //
    public PlayerXp xp = new PlayerXp(); 
    [Header("Bonuses from affixes")]
    public int damageFlatMin;
    public int damageFlatMax;
    public float damageIncreased;     // сумма %, аддитивно
    public float cooldownReduction;   // сумма %
    public float manaCostReduction;   // сумма %
    public float lifeSteal;           // % от нанесённого урона
    #endregion
    void Awake()
    {
        Instance = this;
        //
        xp.current = 0;
        xp.UpdateMax();
    }

    private void Start()
    {
        // Stats
        statAttack = new PlayerStatAttack() { current = 0 };
        statDefense = new PlayerStatDefense() { current = 0 };
        statSpeed = new PlayerStatSpeed() { current = 0 };
        statDexterity = new PlayerStatDexterity() { current = 0 };
        statVitality = new PlayerStatVitality() { current = 0 };
        statWisdom = new PlayerStatWisdom() { current = 0 };
        stats = new PlayerStat[] {
            statAttack,
            statDefense,
            statSpeed,
            statDexterity,
            statVitality,
            statWisdom
        };
        // Init values
        // Attack
        // Defense
        // Speed
        moveSpeed.amount = statSpeed.GetMoveSpeed();
        // Dexterity
        attacksPerSecond.amount = statDexterity.GetAttacksPerSecond();
        attacksPerSecond.onChange.AddListener(OnAttackSpeedUpdate);
        OnAttackSpeedUpdate();
        // Vitality
        healthMax = 10;
        health = 10;
        healthRegen = statVitality.GetHealthRegen();
        // Wisdom
        manaMax = 10;
        mana = 10;
        manaRegen = statWisdom.GetManaRegen();
        //
        effects.host = this;
        host = PlayerController.Instance;
        if (PlayerInventory.inst)
        {
            weapon.AttachItemSlot(PlayerInventory.inst.slotWeapon);
            skill.AttachItemSlot(PlayerInventory.inst.slotSkill);
        }
        UI.FreeSpaceController.inst.clicker.onRightPressed.AddListener(TryToUseSkill);
    }

    private void Update()
    {
        effects.ProcessEffects();
        HandleRegeneration();
        skill.CountCooldown();
        DebugControlStats();
        DebugControlDebuff();
    }

    #region Combat & Skills
    public int GetDamageValueMultiplied()
    {
        float roll = weapon.GetDamageValue() + Random.Range(damageFlatMin, damageFlatMax + 1);
        float mult = statAttack.attackMultiplier * (1f + damageIncreased / 100f);
        return Mathf.Max(1, Mathf.CeilToInt(roll * mult));
    }
    public void GetDamageRange(int baseMin, int baseMax, out int min, out int max)
    {
        float mult = statAttack.attackMultiplier * (1f + damageIncreased / 100f);
        min = Mathf.Max(1, Mathf.CeilToInt((baseMin + damageFlatMin) * mult));
        max = Mathf.Max(1, Mathf.CeilToInt((baseMax + damageFlatMax) * mult));
        if (max < min) max = min;
    }
    public const float ANIMATION_SECOND = 60f;
    public const float ANIMATION_TIME = 40f;
    public static float GetAnimationProp() => (ANIMATION_TIME / ANIMATION_SECOND);
    void OnAttackSpeedUpdate()
    {
        PlayerController.Instance.animator.SetFloat(
            "AttackSpeed",
            attacksPerSecond.Result * GetAnimationProp()
            );
    }
    // Use Skill
    void TryToUseSkill()
    {
        if (!PlayerController.isControllable) return;

        if (skill.IsEmpty)
        {
            ShowFloatingError("Skill is EMPTY !");
            return;
        }

        if (!skill.IsReady())
        {
            ShowFloatingError("Skill is NOT READY !", "Sounds/UI/Time Tick 2", 0.3f);
            return;
        }

        if (!skill.IsEnoughMana())
        {
            ShowFloatingError("Not enough mana");
            return;
        }

        skill.Use();

        var skillData = skill.GetSkillData();
        Sound.Play3D(skillData.soundInteract, skillData.soundInteractVolume, PlayerController.GetPosition());
    }
    #endregion

    #region UI Helpers
    private void ShowFloatingError(string message, string soundName = "Sounds/UI/Error", float soundVolume = 1f)
    {
        Sound.Play(soundName, soundVolume);

        var txt = UI.FloatText.Create();
        txt.text.text = message;
        txt.text.color = Color.red;

        if (CursorController.inst != null)
        {
            txt.rectTransform.anchoredPosition = CursorController.inst.rectTransform.anchoredPosition;
        }

        txt.lifeTime = 0.5f;
        txt.lifeTimeMax = 0.5f;
    }
    #endregion
}
