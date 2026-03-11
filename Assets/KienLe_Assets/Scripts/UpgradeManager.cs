using UnityEngine;

public enum UpgradeType { MoveSpeed, MaxHP, Damage, MaxEnergy }

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    public const int MAX_LEVEL = 3;

    // Bonus per level
    private const float SPEED_BONUS_PER_LEVEL   = 5f;
    private const float HP_BONUS_PER_LEVEL       = 100f;
    private const float DAMAGE_BONUS_PER_LEVEL   = 10f;
    private const float ENERGY_BONUS_PER_LEVEL   = 100f;

    // Gold cost per level [lv0→1, lv1→2, lv2→3]
    private readonly int[] speedCost  = { 20, 40, 60 };
    private readonly int[] hpCost     = { 25, 50, 75 };
    private readonly int[] damageCost = { 30, 60, 90 };
    private readonly int[] energyCost = { 25, 50, 75 };

    // Current levels (0 = not upgraded)
    public int speedLevel  { get; private set; }
    public int hpLevel     { get; private set; }
    public int damageLevel { get; private set; }
    public int energyLevel { get; private set; }

    public delegate void OnUpgradeChanged();
    public event OnUpgradeChanged onUpgradeChanged;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        LoadUpgrades();
    }

    void Start()
    {
        ApplyAllUpgrades();
    }

    public int GetLevel(UpgradeType type)
    {
        return type switch
        {
            UpgradeType.MoveSpeed  => speedLevel,
            UpgradeType.MaxHP      => hpLevel,
            UpgradeType.Damage     => damageLevel,
            UpgradeType.MaxEnergy  => energyLevel,
            _ => 0
        };
    }

    public int GetCost(UpgradeType type)
    {
        int level = GetLevel(type);
        if (level >= MAX_LEVEL) return -1; // max
        return type switch
        {
            UpgradeType.MoveSpeed  => speedCost[level],
            UpgradeType.MaxHP      => hpCost[level],
            UpgradeType.Damage     => damageCost[level],
            UpgradeType.MaxEnergy  => energyCost[level],
            _ => 0
        };
    }

    public string GetUpgradeName(UpgradeType type)
    {
        return type switch
        {
            UpgradeType.MoveSpeed  => "Move Speed",
            UpgradeType.MaxHP      => "Max HP",
            UpgradeType.Damage     => "Damage",
            UpgradeType.MaxEnergy  => "Max Energy",
            _ => ""
        };
    }

    public string GetUpgradeIcon(UpgradeType type)
    {
        return type switch
        {
            UpgradeType.MoveSpeed  => "👟",
            UpgradeType.MaxHP      => "❤️",
            UpgradeType.Damage     => "⚔️",
            UpgradeType.MaxEnergy  => "⚡",
            _ => ""
        };
    }

    public string GetBonusDescription(UpgradeType type)
    {
        return type switch
        {
            UpgradeType.MoveSpeed  => $"+{SPEED_BONUS_PER_LEVEL}/lv",
            UpgradeType.MaxHP      => $"+{HP_BONUS_PER_LEVEL}/lv",
            UpgradeType.Damage     => $"+{DAMAGE_BONUS_PER_LEVEL}/lv",
            UpgradeType.MaxEnergy  => $"+{ENERGY_BONUS_PER_LEVEL}/lv",
            _ => ""
        };
    }

    // Try to purchase upgrade. Returns true if successful.
    public bool TryUpgrade(UpgradeType type)
    {
        int level = GetLevel(type);
        if (level >= MAX_LEVEL)
        {
            Debug.Log($"[Upgrade] {type} already max level!");
            return false;
        }

        int cost = GetCost(type);
        int gold = InventoryManager.Instance.GetResourceAmount("Gold");

        if (gold < cost)
        {
            Debug.Log($"[Upgrade] Not enough Gold! Need {cost}, have {gold}");
            return false;
        }

        InventoryManager.Instance.RemoveResource("Gold", cost);

        switch (type)
        {
            case UpgradeType.MoveSpeed:  speedLevel++;  break;
            case UpgradeType.MaxHP:      hpLevel++;     break;
            case UpgradeType.Damage:     damageLevel++; break;
            case UpgradeType.MaxEnergy:  energyLevel++; break;
        }

        SaveUpgrades();
        ApplyAllUpgrades();
        onUpgradeChanged?.Invoke();

        Debug.Log($"[Upgrade] {type} upgraded to level {GetLevel(type)}!");
        return true;
    }

    void ApplyAllUpgrades()
    {
        PlayerStats stats = FindObjectOfType<PlayerStats>();
        PlayerController controller = FindObjectOfType<PlayerController>();
        if (stats == null) return;

        // Apply HP bonus cumulatively
        stats.maxHP = 100f + (hpLevel * HP_BONUS_PER_LEVEL);
        if (stats.currentHP > stats.maxHP) stats.currentHP = stats.maxHP;

        // Apply Energy bonus
        stats.maxStamina = 100f + (energyLevel * ENERGY_BONUS_PER_LEVEL);
        if (stats.currentStamina > stats.maxStamina) stats.currentStamina = stats.maxStamina;

        // Apply Damage bonus
        stats.currentDamage = stats.baseDamage + (damageLevel * DAMAGE_BONUS_PER_LEVEL);

        // Apply Speed bonus
        if (controller != null)
        {
            controller.ApplySpeedUpgrade(speedLevel * SPEED_BONUS_PER_LEVEL);
        }

        Debug.Log($"[Upgrade] Stats applied — HP:{stats.maxHP} Energy:{stats.maxStamina} Dmg:{stats.currentDamage}");
    }

    void SaveUpgrades()
    {
        PlayerPrefs.SetInt("Upgrade_Speed",  speedLevel);
        PlayerPrefs.SetInt("Upgrade_HP",     hpLevel);
        PlayerPrefs.SetInt("Upgrade_Damage", damageLevel);
        PlayerPrefs.SetInt("Upgrade_Energy", energyLevel);
        PlayerPrefs.Save();
    }

    void LoadUpgrades()
    {
        speedLevel  = PlayerPrefs.GetInt("Upgrade_Speed",  0);
        hpLevel     = PlayerPrefs.GetInt("Upgrade_HP",     0);
        damageLevel = PlayerPrefs.GetInt("Upgrade_Damage", 0);
        energyLevel = PlayerPrefs.GetInt("Upgrade_Energy", 0);
    }
}
