using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private SlotMachineController slotMachine;
    [SerializeField] private BetManager betManager;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip backgroundClip;
    [SerializeField] private AudioClip reelingClip;
    [SerializeField] private AudioClip betClip;
    [SerializeField] private AudioClip jackpotClip;
    [SerializeField] private AudioClip doubleClip;
    [SerializeField] private AudioClip loseClip;

    [Header("Volumes")]
    [SerializeField] [Range(0f, 1f)] private float backgroundVolume = 0.5f;
    [SerializeField] [Range(0f, 1f)] private float reelingVolume = 0.8f;
    [SerializeField] [Range(0f, 1f)] private float sfxVolume = 1f;

    private AudioSource musicSource;
    private AudioSource reelingSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        // Separate sources so stopping reeling won't cut off BGM or SFX
        musicSource = CreateSource(backgroundClip, backgroundVolume, true);
        reelingSource = CreateSource(reelingClip, reelingVolume, true);
        sfxSource = CreateSource(null, sfxVolume, false);
        musicSource.Play();
    }

    private void Start()
    {
        slotMachine.OnSpinStarted += StartReeling;
        slotMachine.OnSpinFinished += PlayOutcome;
        betManager.OnBetPlaced += PlayBet;
    }

    private void PlayBet() => PlaySfx(betClip);
    private void StartReeling() => reelingSource.Play();

    private void PlayOutcome(int matchCount)
    {
        reelingSource.Stop();
        AudioClip clip = matchCount >= 3 ? jackpotClip : matchCount == 2 ? doubleClip : loseClip;
        PlaySfx(clip);
    }

    private void PlaySfx(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    private AudioSource CreateSource(AudioClip clip, float volume, bool loop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.clip = clip;
        source.volume = volume;
        source.loop = loop;
        return source;
    }
}
