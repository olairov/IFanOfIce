using System.Collections.Generic;
using UnityEngine;

public class ParticlesContainer : MonoBehaviour
{
    [SerializeField] private List<ParticleSystem> particles;
    private bool particlesEnabled;
    public bool ParticlesEnabled => particlesEnabled;

    public void EnableParticles()
    {
        foreach (ParticleSystem particle in particles)
        {
            particle.Play();
        }
    }

    public void DisableParticles()
    {
        foreach (ParticleSystem particle in particles)
        {
            particle.Stop();
        }
    }
}
