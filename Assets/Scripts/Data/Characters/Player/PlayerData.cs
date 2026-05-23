using UnityEngine;

[CreateAssetMenu(menuName = "Data/Character/Player")]
public class PlayerData : ScriptableObject
{
    public PlayerBaseData baseData;
    public PlayerGroundedData groundedData;
    public PlayerAirborneData airborneData;
    public PlayerBattleData battleData;
}
