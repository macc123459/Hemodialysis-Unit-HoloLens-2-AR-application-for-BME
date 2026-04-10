using UnityEngine;

public class SignalPointerMotion : MonoBehaviour
{
    [Header("Spin")]
    public Vector3 rotationAxis = Vector3.up;
    public float spinSpeed = 60f;
    public Space rotationSpace = Space.Self;

    [Header("Double Jump")]
    public float firstJumpHeight = 0.015f;
    public float secondJumpHeight = 0.035f;
    public float jumpDuration = 0.35f;
    public float pauseBetweenJumps = 0.12f;
    public float pauseAfterCycle = 0.45f;

    private Vector3 startLocalPosition;
    private float timer = 0f;

    private enum JumpPhase
    {
        FirstJump,
        PauseBetween,
        SecondJump,
        PauseAfter
    }

    private JumpPhase currentPhase = JumpPhase.FirstJump;

    void Start()
    {
        startLocalPosition = transform.localPosition;
    }

    void Update()
    {
        // 1. Self spinning
        transform.Rotate(rotationAxis.normalized, spinSpeed * Time.deltaTime, rotationSpace);

        // 2. Double jump
        timer += Time.deltaTime;

        switch (currentPhase)
        {
            case JumpPhase.FirstJump:
                PlayJump(firstJumpHeight);

                if (timer >= jumpDuration)
                {
                    timer = 0f;
                    transform.localPosition = startLocalPosition;
                    currentPhase = JumpPhase.PauseBetween;
                }
                break;

            case JumpPhase.PauseBetween:
                transform.localPosition = startLocalPosition;

                if (timer >= pauseBetweenJumps)
                {
                    timer = 0f;
                    currentPhase = JumpPhase.SecondJump;
                }
                break;

            case JumpPhase.SecondJump:
                PlayJump(secondJumpHeight);

                if (timer >= jumpDuration)
                {
                    timer = 0f;
                    transform.localPosition = startLocalPosition;
                    currentPhase = JumpPhase.PauseAfter;
                }
                break;

            case JumpPhase.PauseAfter:
                transform.localPosition = startLocalPosition;

                if (timer >= pauseAfterCycle)
                {
                    timer = 0f;
                    currentPhase = JumpPhase.FirstJump;
                }
                break;
        }
    }

    void PlayJump(float height)
    {
        float t = Mathf.Clamp01(timer / jumpDuration);

        // Sine jump: smoothly up then down
        float yOffset = Mathf.Sin(t * Mathf.PI) * height;

        transform.localPosition = startLocalPosition + new Vector3(0f, yOffset, 0f);
    }
}