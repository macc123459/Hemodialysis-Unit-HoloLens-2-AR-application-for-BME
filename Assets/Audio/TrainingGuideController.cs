using UnityEngine;
using UnityEngine.Events;
using System.Collections;

[System.Serializable]
public class TrainingStep
{
    public string stepName;
    public AudioClip guideClip;

    [TextArea(2, 5)]
    public string note;

    public UnityEvent onStepPlayed;
    public UnityEvent onStepCompleted;
}

public class TrainingGuideController : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Header("Steps")]
    public TrainingStep[] steps;

    [Header("Flow")]
    public int currentStepIndex = -1;
    public bool autoPlayNextWhenCompleted = true;
    public float nextStepDelay = 0.3f;

    private Coroutine nextStepRoutine;
    private Coroutine delayedPlayRoutine;

    public void PlayStep(int index)
    {
        if (index < 0 || index >= steps.Length)
        {
            Debug.LogWarning("PlayStep: invalid index " + index);
            return;
        }

        currentStepIndex = index;

        if (audioSource != null && steps[index].guideClip != null)
        {
            audioSource.Stop();
            audioSource.clip = steps[index].guideClip;
            audioSource.Play();
        }

        Debug.Log("Play Step: " + steps[index].stepName);
        steps[index].onStepPlayed?.Invoke();
    }

    public void PlayStepDelayed(int index, float delay)
    {
        if (delayedPlayRoutine != null)
            StopCoroutine(delayedPlayRoutine);

        delayedPlayRoutine = StartCoroutine(PlayStepAfterDelay(index, delay));
    }

    public void PlayCurrentStep()
    {
        if (currentStepIndex >= 0 && currentStepIndex < steps.Length)
        {
            PlayStep(currentStepIndex);
        }
    }

    public void PlayNextStep()
    {
        int nextIndex = currentStepIndex + 1;

        if (nextIndex < steps.Length)
        {
            PlayStep(nextIndex);
        }
        else
        {
            Debug.Log("No more steps.");
        }
    }

    public void CompleteCurrentStep()
    {
        if (currentStepIndex < 0 || currentStepIndex >= steps.Length)
        {
            Debug.LogWarning("CompleteCurrentStep: no valid current step.");
            return;
        }

        Debug.Log("Complete Step: " + steps[currentStepIndex].stepName);
        steps[currentStepIndex].onStepCompleted?.Invoke();

        if (autoPlayNextWhenCompleted)
        {
            if (nextStepRoutine != null)
                StopCoroutine(nextStepRoutine);

            nextStepRoutine = StartCoroutine(PlayNextAfterDelay());
        }
    }

    public void CompleteStep(int index)
    {
        if (index < 0 || index >= steps.Length)
        {
            Debug.LogWarning("CompleteStep: invalid index " + index);
            return;
        }

        currentStepIndex = index;
        CompleteCurrentStep();
    }

    public void ReplayCurrentInstruction()
    {
        PlayCurrentStep();
    }

    public void StopInstruction()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }

        if (delayedPlayRoutine != null)
        {
            StopCoroutine(delayedPlayRoutine);
            delayedPlayRoutine = null;
        }
    }

    public void PlayStep0After2Seconds()
    {
        PlayStepDelayed(0, 2f);
    }

    private IEnumerator PlayNextAfterDelay()
    {
        yield return new WaitForSeconds(nextStepDelay);
        PlayNextStep();
    }

    private IEnumerator PlayStepAfterDelay(int index, float delay)
    {
        yield return new WaitForSeconds(delay);
        PlayStep(index);
    }
}