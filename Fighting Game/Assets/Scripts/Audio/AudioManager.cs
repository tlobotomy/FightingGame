using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour {
    public static AudioManager Instance { get; private set; }

    [SerializeField] AudioMixer mixer;
    [SerializeField] AudioMixerGroup sfxGroup, voiceGroup, uiGroup, musicGroup;

    AudioSource[] sfxPool;
    AudioSource voice, ui, music;
    int next;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap() {
        if (Instance == null) Instantiate(Resources.Load<AudioManager>("AudioManager"));
    }

    void Awake() {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxPool = new AudioSource[16];
        for (int i = 0; i < sfxPool.Length; i++) sfxPool[i] = MakeSource(sfxGroup);
        voice = MakeSource(voiceGroup);
        ui = MakeSource(uiGroup);
        ui.ignoreListenerPause = true;
        music = MakeSource(musicGroup);
        music.loop = true;
    }

    void Start()  // not Awake: mixer params can fail to apply there in builds
    {
        foreach (var p in new[] { "MasterVol", "MusicVol", "SFXVol", "VoiceVol", "UIVol" })
            SetVolume(p, GetVolume(p));
    }

    AudioSource MakeSource(AudioMixerGroup group) {
        var s = gameObject.AddComponent<AudioSource>();
        s.outputAudioMixerGroup = group;
        s.playOnAwake = false;
        return s;
    }

    // ---- Play methods ----
    public void PlaySFX(AudioClip clip, float volume = 1f) {
        if (clip == null) return;
        var s = sfxPool[next];                       // round-robin: oldest sound gets replaced
        next = (next + 1) % sfxPool.Length;
        s.clip = clip;
        s.volume = volume;
        s.pitch = Random.Range(0.97f, 1.03f);
        s.Play();
    }

    public void PlaySFX(AudioClip[] clips, float volume = 1f)   // random variant
    {
        if (clips != null && clips.Length > 0)
            PlaySFX(clips[Random.Range(0, clips.Length)], volume);
    }

    public void PlayVoice(AudioClip clip) { if (clip) voice.PlayOneShot(clip); }
    public void PlayUI(AudioClip clip) { if (clip) ui.PlayOneShot(clip); }

    public void PlayMusic(AudioClip clip) {
        if (music.clip == clip && music.isPlaying) return;
        music.clip = clip;
        music.Play();
    }

    // ---- Volume (slider value 0..1) ----
    public void SetVolume(string param, float value) {
        mixer.SetFloat(param, value <= 0.0001f ? -80f : Mathf.Log10(value) * 20f);
        PlayerPrefs.SetFloat(param, value);
    }
    public float GetVolume(string param) => PlayerPrefs.GetFloat(param, 1f);
}