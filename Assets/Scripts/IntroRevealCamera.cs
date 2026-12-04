using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CameraFollow))]
public class IntroRevealCamera : MonoBehaviour
{
    [Header("Optional Player Lock During Reveal")]
    [SerializeField] private MonoBehaviour playerMovementScript;

    [Header("2-Second Reveal Orbit Framing")]
    [SerializeField] private float revealDuration = 2.0f;
    [SerializeField] private float startDistance = 12.0f;
    [SerializeField] private float startPitch = 38.0f;
    [SerializeField] private float startYawOffset = -40.0f;
    [SerializeField] private float endPitch = 18.0f;

    private CameraFollow cameraFollow;

    private void Awake()
    {
        cameraFollow = GetComponent<CameraFollow>();
    }

    private void Start()
    {
        if (cameraFollow.target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) cameraFollow.target = playerObj.transform;
        }

        if (cameraFollow.target != null)
            StartCoroutine(PlayIntroReveal());
    }

    private IEnumerator PlayIntroReveal()
    {
        cameraFollow.enabled = false;
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        Transform target = cameraFollow.target;
        float endYaw = target.eulerAngles.y;
        float startYaw = endYaw + startYawOffset;
        float endDistance = cameraFollow.distance;

        float elapsed = 0f;

        while (elapsed < revealDuration)
        {
            if (!PauseMenu.IsPaused)
                elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / revealDuration);
            float eased = Mathf.SmoothStep(0f, 1f, t);

            float currentYaw = Mathf.LerpAngle(startYaw, endYaw, eased);
            float currentPitch = Mathf.Lerp(startPitch, endPitch, eased);
            float currentDist = Mathf.Lerp(startDistance, endDistance, eased);

            Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
            Vector3 focusPoint = target.position + cameraFollow.targetOffset;
            transform.rotation = rotation;
            transform.position = rotation * new Vector3(0f, 0f, -currentDist) + focusPoint;

            yield return null;
        }

        // Land precisely on the final gameplay orbit pose and hand off to CameraFollow
        Quaternion finalRot = Quaternion.Euler(endPitch, endYaw, 0f);
        Vector3 finalFocus = target.position + cameraFollow.targetOffset;
        transform.rotation = finalRot;
        transform.position = finalRot * new Vector3(0f, 0f, -endDistance) + finalFocus;

        cameraFollow.SyncAnglesFromTransform();
        cameraFollow.enabled = true;

        if (playerMovementScript != null)
            playerMovementScript.enabled = true;
    }
}