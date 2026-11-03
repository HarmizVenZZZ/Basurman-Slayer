using UnityEngine;

public class SoundCollector : MonoBehaviour
{
    public AudioSource[] soundsFootStep;
    public AudioSource[] soundsImpact;
    public AudioSource soundsRandom;
    public AudioSource soundsDeath;
    int footStepCounter;
    int attackCounter;
    int impactCounter;
    // Control footstep
    public float timeToFootstep = 0;
    public float timeToFootstepMax = 1f;
    public void TrackTimeOfFootstep(float multi)
    {
        timeToFootstep += Time.deltaTime * multi;
        if (timeToFootstep >= timeToFootstepMax)
        {
            timeToFootstep -= timeToFootstepMax;
            PlayFootStep();
        }
    }
    public void ZeroingTimeOfFootstep()
    {
        timeToFootstep = 0;
    }
    // Play sound from soundbank
    public void PlayFootStep()
    {
        soundsFootStep[footStepCounter].Play();
        footStepCounter = Utils.CycleValue(footStepCounter + 1, soundsFootStep.Length);
    }
    public void PlayImpact()
    {
        soundsImpact[impactCounter].Play();
        impactCounter = Utils.CycleValue(impactCounter + 1, soundsImpact.Length);
    }
    public void PlayRandom()
    {
        soundsRandom.Play();//randomSounds[Random.Range(0, randomSounds.Length)].Play();
    }
}
