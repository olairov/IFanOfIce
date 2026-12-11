using System.Collections.Generic;
using UnityEngine;

public class ParticlesContainer : MonoBehaviour
{
    [SerializeField] private List<ParticleSystem> particles;
    private bool particlesEnabled;
    public bool ParticlesEnabled => particlesEnabled;

    public void EnableParticles()
    {
        Debug.Log("Agwe");
        foreach (ParticleSystem particle in particles)
        {
            particle.Play();
        }
        particlesEnabled = true;
    }

    public void DisableParticles()
    {
        foreach (ParticleSystem particle in particles)
        {
            particle.Stop();
        }
        particlesEnabled = false;
    }

    public void ChangeSize(float sizeMultiplier)
    {
        foreach (ParticleSystem particle in particles)
        {
            particle.transform.localScale = Vector3.one * sizeMultiplier;
        }
    }
}
