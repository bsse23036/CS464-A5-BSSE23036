using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimatedDoor : MonoBehaviour
{
    [Header("Door References")]
    [SerializeField] private Collider doorLeafCollider;
    [SerializeField] private AudioSource doorAudio;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

    [Header("Trigger Settings")]
    [SerializeField] private bool openOnStart = false;
    [SerializeField] private float startDelay = 0.25f;

    private Animator animator;
    private bool isOpen;

    private static readonly int OpenHash = Animator.StringToHash("Open");
    private static readonly int CloseHash = Animator.StringToHash("Close");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (doorAudio == null)
            doorAudio = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (openOnStart)
            Invoke(nameof(TriggerOpen), startDelay);
    }

    public void TriggerOpen()
    {
        if (isOpen) return;
        isOpen = true;
        animator.ResetTrigger(CloseHash);
        animator.SetTrigger(OpenHash);
    }

    public void TriggerClose()
    {
        if (!isOpen) return;
        isOpen = false;
        animator.ResetTrigger(OpenHash);
        animator.SetTrigger(CloseHash);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!openOnStart && other.CompareTag("Player"))
            TriggerOpen();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!openOnStart && other.CompareTag("Player"))
            TriggerClose();
    }

    // Animation Event 1: Fires on DoorOpen (Frame 2)
    public void OnDoorOpenStart()
    {
        if (doorAudio != null && openClip != null)
            doorAudio.PlayOneShot(openClip);
    }

    // Animation Event 2: Fires on DoorOpen (Frame 45)
    public void OnDoorOpened()
    {
        if (doorLeafCollider != null)
            doorLeafCollider.enabled = false;
    }

    // Animation Event 3: Fires on DoorClose (Frame 5)
    public void OnDoorCloseStart()
    {
        if (doorLeafCollider != null)
            doorLeafCollider.enabled = true;

        if (doorAudio != null && closeClip != null)
            doorAudio.PlayOneShot(closeClip);
    }
}