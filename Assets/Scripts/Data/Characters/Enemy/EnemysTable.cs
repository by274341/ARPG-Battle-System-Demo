using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemysTable", menuName = "Data/Character/Enemy/EnemysTable")]
public class EnemysTable : ScriptableObject
{
    public List<ObjectMask> enemyMaskList;
}
