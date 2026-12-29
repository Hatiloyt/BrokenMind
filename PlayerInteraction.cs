using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;

    [Header("Interaction")]
    public float interactionDistance = 3f;
    public float gazeDistance = 12f;

    [Header("Sitting")]
    public float cameraSittingHeight = 0.7f;

    [Header("UI")]
    public TextMeshProUGUI interactionText;

    private ChairInteraction currentChair;
    private WeirdoInteraction currentNPC;
    private bool npcInRange;

    private CharacterController controller;
    private FirstPersonController playerMovement;

    private bool isSitting;

    private Vector3 standingPosition;
    private Quaternion standingRotation;

    private Vector3 standingCameraPosition;
    private Quaternion standingCameraRotation;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        playerMovement = GetComponent<FirstPersonController>();

        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isSitting)
        {
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
                StandUp();

            return;
        }

        CheckForInteraction();

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (currentNPC != null && npcInRange)
            {
                currentNPC.StartDialogue();
            }
            else if (currentChair != null)
            {
                SitDown();
            }
        }
    }

    private void CheckForInteraction()
    {
        ChairInteraction foundChair = null;
        WeirdoInteraction foundNPC = null;
        npcInRange = false;

        if (playerCamera != null)
        {
            Ray ray = new Ray(
                playerCamera.transform.position,
                playerCamera.transform.forward
            );

            if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                Mathf.Max(interactionDistance, gazeDistance),
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Collide))
            {
                foundNPC = hit.collider
                    .GetComponentInParent<WeirdoInteraction>();

                if (foundNPC != null)
                {
                    foundNPC = foundNPC.DialogueOwner;
                    npcInRange = hit.distance <= gazeDistance;
                }
                else if (hit.distance <= interactionDistance)
                {
                    foundChair = hit.collider
                        .GetComponentInParent<ChairInteraction>();
                }
            }
        }

        if (currentChair != foundChair)
        {
            if (currentChair != null)
                currentChair.SetHighlight(false);

            currentChair = foundChair;

            if (currentChair != null)
                currentChair.SetHighlight(true);
        }

        if (currentNPC != foundNPC)
        {
            if (currentNPC != null)
                currentNPC.SetLooking(false, playerCamera);
            currentNPC = foundNPC;
            if (currentNPC != null)
                currentNPC.SetLooking(true, playerCamera);
        }

        if (interactionText != null)
        {
            bool canInteract = currentChair != null && currentNPC == null;

            interactionText.gameObject.SetActive(canInteract);

            if (canInteract)
                interactionText.text = "[E] Sit";
        }
    }

    private void OnDisable()
    {
        if (currentNPC != null)
            currentNPC.SetLooking(false, playerCamera);
        if (currentChair != null)
            currentChair.SetHighlight(false);
        currentNPC = null;
        currentChair = null;
    }

    private void SitDown()
    {
        if (currentChair == null)
            return;

        standingPosition = transform.position;
        standingRotation = transform.rotation;

        standingCameraPosition =
            playerCamera.transform.localPosition;

        standingCameraRotation =
            playerCamera.transform.localRotation;

        Vector3 sitPosition = currentChair.GetSitPosition();

        currentChair.SetHighlight(false);
        currentChair = null;

        if (controller != null)
            controller.enabled = false;

        transform.position = sitPosition;

        if (controller != null)
            controller.enabled = true;

        playerCamera.transform.localPosition =
            new Vector3(0f, cameraSittingHeight, 0f);

        if (playerMovement != null)
            playerMovement.SetSitting(true);

        isSitting = true;

        if (interactionText != null)
            interactionText.gameObject.SetActive(false);
    }

    private void StandUp()
    {
        if (controller != null)
            controller.enabled = false;

        transform.position = standingPosition;
        transform.rotation = standingRotation;

        playerCamera.transform.localPosition =
            standingCameraPosition;

        playerCamera.transform.localRotation =
            standingCameraRotation;

        if (controller != null)
            controller.enabled = true;

        if (playerMovement != null)
            playerMovement.SetSitting(false);

        isSitting = false;
    }
}
