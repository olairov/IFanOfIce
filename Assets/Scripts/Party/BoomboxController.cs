using UnityEngine;

public class BoomboxController : MonoBehaviour
{
    [SerializeField] private float innerAudioRadius = 15f;
    [SerializeField] private float outerAudioRadius = 30f;
    private float AudioRadiusThickness;

    private AudioSource musicSource;
    private float originalGameMusicVol;
    private Transform playerTransform;

    void Start()
    {
        if (GameManager.Instance)
        {
            musicSource = GameManager.Instance.musicAudioSource;
            playerTransform = GameManager.Instance.playerTransform;
        }

        AudioRadiusThickness = outerAudioRadius - innerAudioRadius;
        if (musicSource)
            originalGameMusicVol = musicSource.volume;
    }

    void Update()
    {
        UpdateGameMusicVolume();
    }

    private void UpdateGameMusicVolume()
    {
        if (!musicSource || !playerTransform)
            return;

        float distanceToPlayer = Vector3.Distance(
            transform.position, playerTransform.position);
        float volume = Mathf.Clamp01(
            (distanceToPlayer - innerAudioRadius) / AudioRadiusThickness);
        musicSource.volume = originalGameMusicVol * volume;
    }
}
