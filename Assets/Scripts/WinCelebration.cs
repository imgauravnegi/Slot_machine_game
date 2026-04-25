using UnityEngine;
using System.Collections;


public class WinCelebration : MonoBehaviour
{
    public ParticleSystem coinParticles;
    public float celebrationDuration = 2.5f;

    private void Awake()
    {
        if (coinParticles == null)
            coinParticles = GetComponent<ParticleSystem>();

        // Stop any auto-play; we control it manually
        if (coinParticles != null)
            coinParticles.Stop();
    }

   
    public void TriggerCelebration(bool isJackpot)
    {
        if (coinParticles == null) return;
        StartCoroutine(CelebrationCoroutine(isJackpot));
    }

    private IEnumerator CelebrationCoroutine(bool isJackpot)
    {
        // Jackpot = emit more particles
        var emission = coinParticles.emission;
        emission.rateOverTime = isJackpot ? 80f : 30f;

        coinParticles.Play();
        yield return new WaitForSeconds(celebrationDuration);
        coinParticles.Stop();
    }
}
