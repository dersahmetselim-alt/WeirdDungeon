using UnityEngine;
using UnityEngine.InputSystem;

public class Chest : MonoBehaviour, IDamageable
{
    [Header("Opening Frames")]
    [SerializeField] Sprite closedSprite;
    [SerializeField] Sprite openingSprite;
    [SerializeField] Sprite openedSprite;
    [SerializeField] float frameDuration = .12f;

    [Header("Mimic Appearing Chance")]
    [SerializeField] bool canBeMimic = true;
    [Range(0, 100)][SerializeField] int mimicChance = 20;
    [SerializeField] Sprite mimicSprite;
    [SerializeField] int mimicDamage = 1;

    [Header("Reward Settings")]
    [SerializeField] GameObject rewardPrefab;
    [SerializeField] int coinRewardCount = 3;

    [Header("Interaction Settings")]
    [SerializeField] float interactionDistance = 1.3f;

    bool isOpened = false;
    bool isMimicTriggered = false;
    SpriteRenderer spriteRenderer;
    Transform playerTransform;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (closedSprite != null) spriteRenderer.sprite = closedSprite;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;
    }

    private void Update()
    {
        if (isOpened || isMimicTriggered) return;
        {
            if (playerTransform != null && Vector2.Distance(transform.position, playerTransform.position) <= interactionDistance)
            {
                bool rightClicked = false;

#if ENABLE_INPUT_SYSTEM
                if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
                {
                    rightClicked = true;
                }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
                if (Input.GetMouseButtonDown(1)){
                    rightClicked = true;
                } 
#endif
                if (rightClicked)
                {
                    Interact();
                }
            }
        }
    }
}
