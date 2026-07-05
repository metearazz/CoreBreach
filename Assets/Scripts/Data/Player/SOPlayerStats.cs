using UnityEngine;

[CreateAssetMenu(fileName = "SOPlayerStats", menuName = "CoreBreach_SO/Player/Stats")]
public class SOPlayerStats : ScriptableObject
{
    [Header("Movement")]
    public float baseMoveSpeed;

    [Header("Health")]
    public int maxHP;

    [Header("Progression")]
    public int baseNextLevelXP;
    public float xpRequirementMultiplier = 1.2f;
}
