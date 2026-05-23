using Cinemachine;
using System.Collections.Generic;
using System;
using UnityEngine;
using System.Collections;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 1000;
    [SerializeField] private int maxDefense = 100;
    [SerializeField] private Animator playerAnim;
    public DamageInfo currentDamageInfo;
    public List<CameraShakeData> shakeDataList;
    public int shakeDataIndex;
    public bool IsDefense;

    public bool IsInvincible;
    private float attackDamage;

    public event EventHandler OnHit;
    public event EventHandler OnDie;

    private float ffTimer, ffTimerTotal;
    public static float stunTime = 0.2f;
    public static bool perfectAvoid = false;

    public float descentSpeed;

    [SerializeField] private float currentHealth;
    [SerializeField] private float currentDefense;

    private bool isBeHit;

    public float Health
    {
        get => currentHealth;
        set => currentHealth = Mathf.Max(0, value);
    }
    public float Defense
    {
        get => currentDefense;
        set => currentDefense = Mathf.Max(0, value);
    }
    public int MaxHealth => maxHealth;
    public int MaxDefense => maxDefense;

    private bool targetAtForward;
    private Vector3 hitDirection;
    private Vector3 hitDistance;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    private void FixedUpdate()
    {
        if(ffTimer > 0f)
        {
            ffTimer -= Time.unscaledDeltaTime;
            playerAnim.speed = Mathf.Lerp(0.1f, 1f, (1 - (ffTimer / ffTimerTotal)));
        }
    }

    /*private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerVFX") && TryGetComponent<Enemy>(out Enemy enemy))
        {
            Debug.Log("Hit Enemy!");
            Debug.Log(currentHealth);
            isEnemyBeHit = true;

            FrameFrozen(stunTime);

            hitDirection = other.transform.position - transform.position;
            hitDirection.Normalize();
            hitDistance = new Vector3(hitDirection.x * PlayerAttackConfig.Instance.CurrentAttack.AttackMoveDistance.x, 
                                      hitDirection.y * PlayerAttackConfig.Instance.CurrentAttack.AttackMoveDistance.y, 
                                      hitDirection.z * PlayerAttackConfig.Instance.CurrentAttack.AttackMoveDistance.z);

            Vector3 enemyForward = enemy.transform.forward;

            float dotProduct = Vector3.Dot(enemyForward, hitDirection);

            if (dotProduct > 0)
            {
                enemyAtForward = true;
            }
            else
            {
                enemyAtForward = false;
            }

            //OnPlayerDamage?.Invoke(enemy);
        }

        if (other.CompareTag("EnemyVFX") && TryGetComponent<Player>(out Player player))
        {
            Debug.Log("Hit Player!");
            if(player.GetPlayerDate().battleData.isAvoid)
            {
                perfectAvoid = true;
            }

            isPlayerBeHit = true;

            hitDirection = other.transform.position - transform.position;
            hitDirection.Normalize();
            hitDistance = new Vector3(hitDirection.x * EnemyAttackConfig.Instance.CurrentAttack.AttackMoveDistance.x, 
                                      hitDirection.y * EnemyAttackConfig.Instance.CurrentAttack.AttackMoveDistance.y, 
                                      hitDirection.z * EnemyAttackConfig.Instance.CurrentAttack.AttackMoveDistance.z);

            Vector3 playerForward = player.transform.forward;

            float dotProduct = Vector3.Dot(playerForward, hitDirection);

            if (dotProduct > 0)
            {
                playerAtForward = true;
            }
            else
            {
                playerAtForward = false;
            }

            //OnEnemyDamage?.Invoke(player);
        }
    }*/

    private void FrameFrozen(float time)
    {
        ffTimer = time;
        ffTimerTotal = time;
    }

    public void TakeDamage(DamageInfo damageInfo)
    {
        currentDamageInfo = damageInfo;
        attackDamage = damageInfo.damage;
        isBeHit = true;
        if(gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            perfectAvoid = true;
            Invoke(nameof(DeactivateAvoid), 0.5f);
        }

        FrameFrozen(stunTime);

        if (IsInvincible && !damageInfo.ignoreInvincibility)
        {
            if(IsDefense)
            {
                UpdateDefenseAfterDamage();
                OnHit?.Invoke(this, EventArgs.Empty);
            }
            
            return;
        }
        
        UpdateHealthAfterDamage();
        OnHit?.Invoke(this, EventArgs.Empty);

        if (damageInfo.knockbackForce > 0f)
        {
            hitDirection = (transform.position - damageInfo.damagePosition).normalized;
            hitDirection.y = damageInfo.knockbackHeight;
            hitDistance = hitDirection * damageInfo.knockbackForce;
        }

        Vector3 playerForward = transform.forward;

        float dotProduct = Vector3.Dot(playerForward, hitDirection);

        if (dotProduct > 0)
        {
            targetAtForward = true;
        }
        else
        {
            targetAtForward = false;
        }
    }

    private void DeactivateAvoid()
    {
        perfectAvoid = false;
    }

    public void UpdateDefenseAfterDamage()
    {
        currentDefense += attackDamage / 5f;
    }

    public void UpdateHealthAfterDamage()
    {
        currentHealth -= attackDamage;

        Debug.Log("attackDamage: " + attackDamage);

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            OnDie?.Invoke(this, EventArgs.Empty);

            OnDie = null;
            return;
        }
    }

    public void AttackGain(float gain = 0)
    {
        float attackDamageGain = 1 + gain;
        attackDamage = currentDamageInfo.damage * attackDamageGain;
    }
    public void HealthGain(float gain = 0)
    {
        currentHealth += gain * maxHealth;

        if(currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    public bool GetTargetAtForward()
    {
        return targetAtForward;
    }

    public Vector3 GetHitDistance()
    {
        Vector3 _hitDistance = hitDistance;
        return _hitDistance;
    }

    public Vector3 GetAttackDirection()
    {
        Vector3 _hitDirection = hitDirection;
        _hitDirection.y = 0f;
        return _hitDirection;
    }

    public bool GetIsBeHit()
    {
        return isBeHit;
    }

    public void ResetIsBeHit()
    {
        isBeHit = false;
    }

    public void SetShakeDataIndex(int index)
    {
        shakeDataIndex = index;
    }

    public void UpdateDefense()
    {
        currentDefense -= Time.unscaledDeltaTime * descentSpeed;
    }
}
