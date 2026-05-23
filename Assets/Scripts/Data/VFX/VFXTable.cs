using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VFXTable", menuName = "Data/VFX/VFXTable")]
public class VFXTable : ScriptableObject
{
    public List<ObjectMask> vfxMaskList;
}
