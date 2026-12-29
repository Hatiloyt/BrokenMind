using TMPro;
using UnityEngine;

public class WeirdoInteraction : MonoBehaviour
{
    [Header("Dialog")]
    [TextArea(2, 5)] public string dialogue = "Was machst du hier?";
    public AudioClip voiceClip;
    public float dialogueDuration = 4f;

    [Header("Floating text")]
    public TMP_FontAsset pixelFont;
    public Vector3 textOffset = new Vector3(0, 2.2f, 0);
    public float textSize = 5f;

    private AudioSource audioSource;
    private Canvas canvas;
    private TextMeshProUGUI label;
    private Camera viewer;
    private Transform dialogueRoot;
    private Renderer[] renderers;
    private bool looking;
    private float dialogueUntil;
    public WeirdoInteraction DialogueOwner { get; private set; }

    private void Awake()
    {
        DialogueOwner = this;
        dialogueRoot = transform;
        for (Transform parent = transform.parent; parent != null; parent = parent.parent)
        {
            WeirdoInteraction[] parts = parent.GetComponentsInChildren<WeirdoInteraction>(true);
            if (parts.Length > 1)
            {
                DialogueOwner = parts[0];
                dialogueRoot = parent;
                break;
            }
        }
        renderers = dialogueRoot.GetComponentsInChildren<Renderer>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    private void CreateLabel()
    {
        GameObject root = new GameObject("Floating NPC Text", typeof(RectTransform), typeof(Canvas));
        canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(560f, 100f);
        rect.localScale = Vector3.one * 0.005f;

        GameObject child = new GameObject("Text", typeof(RectTransform));
        child.transform.SetParent(root.transform, false);
        label = child.AddComponent<TextMeshProUGUI>();
        RectTransform textRect = label.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;
        if (pixelFont != null) label.font = pixelFont;
        label.fontSize = Mathf.Clamp(textSize * 6f, 18f, 48f);
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.outlineColor = new Color32(15, 12, 12, 255);
        label.outlineWidth = 0.25f;
        label.raycastTarget = false;
    }

    private void Start()
    {
        if (DialogueOwner != this) return;
        foreach (MeshFilter filter in dialogueRoot.GetComponentsInChildren<MeshFilter>(true))
        {
            if (filter.sharedMesh == null || filter.GetComponent<Collider>() != null)
                continue;
            MeshCollider collider = filter.gameObject.AddComponent<MeshCollider>();
            collider.sharedMesh = filter.sharedMesh;
        }
    }

    public void SetLooking(bool value, Camera camera)
    {
        viewer = camera;
        if (looking == value) return;
        looking = value;
        if (value)
        {
            if (canvas == null) CreateLabel();
            dialogueUntil = 0f;
            label.text = "E to interact";
            canvas.gameObject.SetActive(true);
            UpdatePosition();
        }
        else
        {
            if (canvas != null) canvas.gameObject.SetActive(false);
            dialogueUntil = 0f;
            if (audioSource != null) audioSource.Stop();
        }
    }

    public void StartDialogue()
    {
        if (!looking || label == null) return;
        label.text = dialogue;
        float duration = Mathf.Max(0.1f, dialogueDuration);
        if (voiceClip != null && audioSource != null)
        {
            audioSource.Stop();
            audioSource.PlayOneShot(voiceClip);
            duration = Mathf.Max(duration, voiceClip.length);
        }
        dialogueUntil = Time.time + duration;
    }

    private void LateUpdate()
    {
        if (!looking || canvas == null) return;
        if (dialogueUntil > 0f && Time.time >= dialogueUntil)
        {
            dialogueUntil = 0f;
            label.text = "E to interact";
        }
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (viewer == null || canvas == null) return;
        Vector3 point = transform.TransformPoint(textOffset);
        if (renderers != null && renderers.Length > 0)
        {
            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);
            point = new Vector3(bounds.center.x, bounds.max.y + 0.35f, bounds.center.z);
        }
        canvas.transform.position = point;
        Vector3 direction = point - viewer.transform.position;
        if (direction.sqrMagnitude > 0.001f)
            canvas.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    private void OnDisable()
    {
        looking = false;
        if (canvas != null) canvas.gameObject.SetActive(false);
        if (audioSource != null) audioSource.Stop();
    }

    private void OnDestroy()
    {
        if (canvas != null) Destroy(canvas.gameObject);
    }
}
