using UnityEngine;

[CreateAssetMenu(menuName = "Data/Character/Enemy/Enemy")]
public class EnemyData : ScriptableObject
{
    public EnemyBaseData baseData;
    public EnemyGroundedData groundedData;
    public EnemyBattleData battleData;
}
