
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class MeleeAttack : MonoBehaviour
{
    [Header("Attack Configuration")]
    [SerializeField] private AttackData attackData;
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private int attackDamage = 20;

    [Header("Game Event")]
    [SerializeField] private GameEventSO attackEvent;

    [Header("Attack Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string swingTrigger = "Swing";

    [Header("Runtime State")]
    [SerializeField] private float cooldownRemaining = 0f;

    private PlayerHealth playerHealth;

    public float CooldownProgress
    {
        get
        {
            if (attackData == null || attackData.cooldown <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(
                cooldownRemaining / attackData.cooldown
            );
        }
    }

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    private void Update()
    {
        if (playerHealth != null &&
            playerHealth.currentHealth <= 0)
        {
            return;
        }

        if (cooldownRemaining > 0f)
        {
            cooldownRemaining -= Time.deltaTime;

            if (cooldownRemaining < 0f)
            {
                cooldownRemaining = 0f;
            }
        }

        if (Keyboard.current != null &&
            Keyboard.current.fKey.wasPressedThisFrame)
        {
            TryAttack();
        }
    }

    private void TryAttack()
    {
        if (cooldownRemaining > 0f)
        {
            return;
        }

        if (attackData == null)
        {
            Debug.LogWarning(
                "MeleeAttack: Attack Data is missing!"
            );
            return;
        }

        cooldownRemaining = attackData.cooldown;

        if (animator != null)
        {
            animator.SetTrigger(swingTrigger);
        }
        else
        {
            Debug.LogWarning(
                "MeleeAttack: Animator not found!"
            );
        }

        if (attackEvent != null)
        {
            attackEvent.Raise();
        }

        Vector3 attackCenter =
            transform.position +
            transform.forward * attackData.attackRange;

        Collider[] hits = Physics.OverlapSphere(
            attackCenter,
            attackData.attackRadius,
            targetLayer
        );

        HashSet<EnemyHealth> damagedEnemies =
            new HashSet<EnemyHealth>();

        foreach (Collider hit in hits)
        {
            HitFlash flash = hit.GetComponent<HitFlash>();

            if (flash == null)
            {
                flash = hit.GetComponentInParent<HitFlash>();
            }

            if (flash != null)
            {
                flash.TriggerFlash();
            }

            EnemyHealth enemyHealth =
                hit.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null &&
                damagedEnemies.Add(enemyHealth))
            {
                enemyHealth.TakeDamage(attackDamage);
            }

            Debug.Log("Melee hit: " + hit.name);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackData == null)
        {
            return;
        }

        Gizmos.color = Color.red;

        Vector3 attackCenter =
            transform.position +
            transform.forward * attackData.attackRange;

        Gizmos.DrawWireSphere(
            attackCenter,
            attackData.attackRadius
        );
    }
}
