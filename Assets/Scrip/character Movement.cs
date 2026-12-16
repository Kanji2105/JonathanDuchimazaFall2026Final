using UnityEngine;
using TMPro;

public class SimplePlayerMove : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 4f;
    public float sprintSpeed = 7f;
    public bool isGrounded = false;

    [Header("Crouching")]
    public float crouchSpeed = 2f;
    public float crouchHeight = 0.5f;
    public float cameraLowering = 1f;
    public float crouchTransitionSpeed = 8f;
    public Transform playerCamera;

    private CapsuleCollider playerCollider;
    private float standingHeight;
    private Vector3 standingCenter;
    private Vector3 standingCameraPosition;
    private bool isCrouching;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float currentStamina = 100f;
    public float staminaDrain = 20f;
    public float staminaRecovery = 15f;
    public float recoveryDelay = 1f;

    private float recoveryTimer = 0f;
    private bool isSprinting = false;

    [Header("Stamina UI")]
    public RectTransform staminaFill;
    public TMP_Text staminaText;

    private float fullBarHeight;

    [Header("Player Audio Sources")]
    public AudioSource footstepAudio;
    public AudioSource breathingAudio;

    [Header("Footstep Sounds")]
    public AudioClip walkingSound;
    public AudioClip runningSound;

    [Header("Breathing Sounds")]
    public AudioClip normalBreathing;
    public AudioClip runningBreathing;

    [Header("Audio Volume")]
    [Range(0f, 1f)]
    public float walkingVolume = 1f;

    [Range(0f, 1f)]
    public float runningVolume = 1f;

    [Range(0f, 1f)]
    public float crouchingVolume = 0.3f;

    [Range(0f, 1f)]
    public float normalBreathingVolume = 0.5f;

    [Range(0f, 1f)]
    public float runningBreathingVolume = 0.7f;

    void Start()
    {
        currentStamina = maxStamina;

        playerCollider = GetComponent<CapsuleCollider>();

        standingHeight = playerCollider.height;
        standingCenter = playerCollider.center;

        if (playerCamera != null)
            standingCameraPosition = playerCamera.localPosition;

        if (staminaFill != null)
            fullBarHeight = staminaFill.rect.height;

        UpdateStaminaUI();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            StopPlayerAudio();
            return;
        }

        UpdateCrouch();

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 move = transform.right * horizontal +
                       transform.forward * vertical;

        if (move.magnitude > 1f)
            move.Normalize();

        bool isMoving = move.sqrMagnitude > 0.01f;

        isSprinting = Input.GetKey(KeyCode.LeftShift) &&
                      isMoving &&
                      currentStamina > 0f &&
                      !isCrouching;

        float currentSpeed = speed;

        if (isCrouching)
            currentSpeed = crouchSpeed;
        else if (isSprinting)
            currentSpeed = sprintSpeed;

        transform.position += move * currentSpeed * Time.deltaTime;

        UpdateStamina();
        UpdatePlayerAudio(isMoving);
    }

    void UpdateCrouch()
    {
        bool wantsCrouch = Input.GetKey(KeyCode.LeftControl);

        if (wantsCrouch)
            isCrouching = true;
        else if (CanStand())
            isCrouching = false;

        float targetHeight = isCrouching
            ? crouchHeight : standingHeight;

        targetHeight = Mathf.Max(
            targetHeight,
            playerCollider.radius * 2f
        );

        playerCollider.height = Mathf.MoveTowards(
            playerCollider.height,
            targetHeight,
            crouchTransitionSpeed * Time.deltaTime
        );

        float heightDifference =
            standingHeight - playerCollider.height;

        playerCollider.center = standingCenter -
            Vector3.up * (heightDifference / 2f);

        if (playerCamera != null)
        {
            float crouchAmount = Mathf.InverseLerp(
                standingHeight,
                Mathf.Max(crouchHeight, playerCollider.radius * 2f),
                playerCollider.height
            );

            playerCamera.localPosition =
                standingCameraPosition -
                Vector3.up * (cameraLowering * crouchAmount);
        }
    }

    bool CanStand()
    {
        float radius = playerCollider.radius;

        Vector3 center = transform.TransformPoint(standingCenter);

        Vector3 top = center + Vector3.up *
            (standingHeight / 2f - radius);

        Vector3 bottom = transform.TransformPoint(
            playerCollider.center
        ) + Vector3.up *
            (playerCollider.height / 2f - radius);

        Collider[] hits = Physics.OverlapCapsule(
            bottom,
            top,
            radius * 0.98f,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        foreach (Collider hit in hits)
        {
            if (hit.transform != transform &&
                !hit.transform.IsChildOf(transform))
                return false;
        }

        return true;
    }

    void UpdateStamina()
    {
        if (isSprinting)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            currentStamina = Mathf.Max(0f, currentStamina);
            recoveryTimer = recoveryDelay;
        }
        else
        {
            if (recoveryTimer > 0f)
                recoveryTimer -= Time.deltaTime;
            else
            {
                currentStamina += staminaRecovery * Time.deltaTime;
                currentStamina = Mathf.Min(maxStamina, currentStamina);
            }
        }

        UpdateStaminaUI();
    }

    void UpdateStaminaUI()
    {
        float percentage = maxStamina > 0f
            ? Mathf.Clamp01(currentStamina / maxStamina)
            : 0f;

        if (staminaFill != null)
        {
            staminaFill.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                fullBarHeight * percentage
            );
        }

        if (staminaText != null)
        {
            staminaText.text =
                "Stamina: " + Mathf.CeilToInt(percentage * 100f) + "%";
        }
    }

    void UpdatePlayerAudio(bool isMoving)
    {
        if (!isMoving)
        {
            StopPlayerAudio();
            return;
        }

        if (isCrouching)
        {
            PlayLoop(
                footstepAudio,
                walkingSound,
                crouchingVolume,
                0.7f
            );

            PlayLoop(
                breathingAudio,
                normalBreathing,
                normalBreathingVolume,
                1f
            );
        }
        else if (isSprinting)
        {
            PlayLoop(
                footstepAudio,
                runningSound,
                runningVolume,
                1f
            );

            PlayLoop(
                breathingAudio,
                runningBreathing,
                runningBreathingVolume,
                1f
            );
        }
        else
        {
            PlayLoop(
                footstepAudio,
                walkingSound,
                walkingVolume,
                1f
            );

            PlayLoop(
                breathingAudio,
                normalBreathing,
                normalBreathingVolume,
                1f
            );
        }
    }

    void PlayLoop(
        AudioSource source,
        AudioClip clip,
        float volume,
        float pitch)
    {
        if (source == null)
            return;

        if (clip == null)
        {
            source.Stop();
            return;
        }

        source.volume = volume;
        source.pitch = pitch;
        source.loop = true;

        if (source.clip != clip)
        {
            source.Stop();
            source.clip = clip;
        }

        if (!source.isPlaying)
            source.Play();
    }

    void StopPlayerAudio()
    {
        if (footstepAudio != null && footstepAudio.isPlaying)
            footstepAudio.Stop();

        if (breathingAudio != null && breathingAudio.isPlaying)
            breathingAudio.Stop();
    }

    void OnDisable()
    {
        StopPlayerAudio();
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Ground"))
            isGrounded = true;
    }

    void OnCollisionExit(Collision col)
    {
        if (col.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }
}