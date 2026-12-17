using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SlotLever : MonoBehaviour
{
    [SerializeField] private SlotMachineController slotMachine;
    [SerializeField] private BetManager betManager;
    [SerializeField] private float pulledDuration = 0.6f;

    [Header("Default State")]
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Vector3 defaultPosition;

    [Header("Pulled State")]
    [SerializeField] private Sprite pulledSprite;
    [SerializeField] private Vector3 pulledPosition;

    private SpriteRenderer leverRenderer;
    private Collider2D leverCollider;
    private Camera mainCamera;
    private bool isPulled;

    private void Awake()
    {
        leverRenderer = GetComponent<SpriteRenderer>();
        leverCollider = GetComponent<Collider2D>();
        mainCamera = Camera.main;
        SetLeverState(defaultSprite, defaultPosition);
    }

    private void Update()
    {
        if (isPulled || slotMachine.IsSpinning || betManager.IsBetPanelOpen) return;

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            // Project pointer to the lever's 2D plane
            Vector2 screenPos = Pointer.current.position.ReadValue();
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(
                screenPos.x, screenPos.y, Mathf.Abs(mainCamera.transform.position.z - transform.position.z)));

            if (leverCollider.OverlapPoint(worldPos))
            {
                betManager.OpenBetPanel();
            }
        }
    }

    public void Pull()
    {
        if (!isPulled) StartCoroutine(PullLever());
    }

    private IEnumerator PullLever()
    {
        isPulled = true;
        SetLeverState(pulledSprite, pulledPosition);
        yield return new WaitForSeconds(pulledDuration);
        SetLeverState(defaultSprite, defaultPosition);
        isPulled = false;
    }

    private void SetLeverState(Sprite sprite, Vector3 position)
    {
        leverRenderer.sprite = sprite;
        transform.localPosition = position;
    }
}
