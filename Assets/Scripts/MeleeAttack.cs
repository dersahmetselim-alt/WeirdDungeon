using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeAttack : MonoBehaviour
{
    [Header("Input and References")]
    [Tooltip("Player/Attack action inside PlayerInputActions")]
    [SerializeField] private InputActionReference attackAction;

    [Tooltip("Character's weapon rotation pivot")]
    [SerializeField] private Transform weaponPivot;

    [Tooltip("Sprite Renderer reference")]
    [SerializeField] private SpriteRenderer swordRenderer;

    [Tooltip("Attack trigger collider reference")]
    [SerializeField] private Collider2D attackCollider;

    [Header("Attack Settings")]
    [Tooltip("Sword's sweep time")]
    [SerializeField] private float attackDuration = .12f;

    [Tooltip("Sword's attack arc")]
    [SerializeField] private float attackArc = 80f;

    [Tooltip("Attack Cooldown")]
    [SerializeField] private float attackCooldown = .25f;

    private Camera mainCamera;
    private bool isAttacking = false;
    private float nextAttackTime = 0f;

    private void Awake()
    {
        mainCamera = Camera.main;

        if (swordRenderer != null ) swordRenderer.enabled = false;
        if (attackCollider != null ) attackCollider.enabled = false;
    }

    private void OnEnable()
    {
        if (attackAction != null) attackAction.action.Enable();
    }

    private void OnDisable()
    {
        if (attackAction != null) attackAction.action.Disable();
    }

    private void Update()
    {
        if (attackAction != null && attackAction.action.WasPressedThisFrame() && Time.time >= nextAttackTime)
        {
            if (!isAttacking)
            {
                StartCoroutine(PerformSlashRoutine());
            }
        }
    }

    private IEnumerator PerformSlashRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(mouseScreen);
        mouseWorld.z = 0;

        Vector3 direction = (mouseWorld - weaponPivot.position).normalized;
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        swordRenderer.enabled = true;
        attackCollider.enabled = true;

        swordRenderer.flipY = (baseAngle > 90f || baseAngle < -90f);

        Quaternion startRot = Quaternion.Euler(0, 0, baseAngle + (attackArc / 2));
        Quaternion endRot = Quaternion.Euler(0, 0, baseAngle - (attackArc / 2));

        float elapsed = 0f;
        while (elapsed < attackDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / attackDuration;

            weaponPivot.rotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        swordRenderer.enabled = false;
        attackCollider.enabled = false;
        isAttacking = false;
    }
}
