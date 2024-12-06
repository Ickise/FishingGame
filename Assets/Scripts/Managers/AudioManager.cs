using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance { private set; get; }

    private AudioSource mainAudioSource;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        mainAudioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(SoundData data)
    {
        //fonction à appeler dans les autres scripts AudioManager.instance.PlaySFX pour ne jouer qu'une seule fois un son
        if (data == null)
        {
            Debug.LogWarning("sound data is not referenced");
            return;
        }
        
        mainAudioSource.PlayOneShot(SetAudioParameters(data).AudioToPlay);
    }

    public void PlayRandomSound(SoundData[] listOfSoundData)
    {
        SoundData randomClip = listOfSoundData[Random.Range(0, listOfSoundData.Length)];

        PlaySound(randomClip);
    }

    public void PlayMusic(SoundData data)
    {
        if (data == null)
            return;
        if (mainAudioSource.isPlaying && mainAudioSource.clip == data)
            return;

        mainAudioSource.clip = SetAudioParameters(data).AudioToPlay;
        mainAudioSource.Play();
    }

    private SoundData SetAudioParameters(SoundData soundData)
    {
        mainAudioSource.volume = soundData.Volume;
        mainAudioSource.pitch = soundData.GetPitch();
        mainAudioSource.outputAudioMixerGroup = soundData.AudioMixerGroup;
        return soundData;
    }
}