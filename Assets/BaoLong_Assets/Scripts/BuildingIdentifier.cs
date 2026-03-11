using UnityEngine;

public enum BuildingType
{
    House,
    Furnace,
    Turret,
    GoldForge
}

public class BuildingIdentifier : MonoBehaviour
{
    public BuildingType buildingType;
}
