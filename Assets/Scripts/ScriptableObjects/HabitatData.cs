using UnityEngine;

[CreateAssetMenu(fileName = "NewHabitatData", menuName = "DinoPark/HabitatData")]
public class HabitatData : ScriptableObject
{
    public string habitatName;
    public Sprite icon;
    public int baseCapacity;
    public float baseIncomePerSecond;
    // extra attributes
}