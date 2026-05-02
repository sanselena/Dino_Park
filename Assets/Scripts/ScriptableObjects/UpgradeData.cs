using UnityEngine;

[CreateAssetMenu(fileName = "NewUpgradeData", menuName = "DinoPark/UpgradeData")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public string description;
    public int cost;
    public float effectValue;
    // For example: public UpgradeType type;
}