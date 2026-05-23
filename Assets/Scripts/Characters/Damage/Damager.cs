
using System.Collections.Generic;
using UnityEngine;

public class Damager : MonoBehaviour
{
    [SerializeField] private LayerMask targetLayerMask;
    [SerializeField] private DamageDataSO damageData;
    private bool isDamageActive = false;

    public void ActivateDamager()
    {
        isDamageActive = true;

        //触发器仅激活0.2秒，避免持续判定
        Invoke(nameof(DeactivateDamager), 0.2f);
    }

    /// <summary>
    /// 关闭触发器
    /// </summary>
    public void DeactivateDamager()
    {
        isDamageActive = false;
    }

    /// <summary>
    /// 打开触发器
    /// </summary>
    public void StartedDamager()
    {
        isDamageActive = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isDamageActive || ((1 << other.gameObject.layer) & targetLayerMask.value) == 0) return;

        HealthSystem healthSystem = other.GetComponent<HealthSystem>();
        if(healthSystem != null)
        {
            DamageInfo damageInfo = new DamageInfo(damageData.baseDamage, damageData.knockbackForce,
                 damageData.knockbackHeight, damageData.ignoreInvincibility, transform.position);

            healthSystem.TakeDamage(damageInfo);

            DeactivateDamager();
        }
    }


}

public struct DamageInfo
{
    public float damage;
    public float knockbackForce;
    public float knockbackHeight;
    public bool ignoreInvincibility;
    public Vector3 damagePosition;

    public DamageInfo(float damage, float knockbackForce, float knockbackHeight,
        bool ignoreInvincibility, Vector3 damagePosition)
    {
        this.damage = damage;
        this.knockbackForce = knockbackForce;
        this.knockbackHeight = knockbackHeight;
        this.ignoreInvincibility = ignoreInvincibility;
        this.damagePosition = damagePosition;
    }
}
