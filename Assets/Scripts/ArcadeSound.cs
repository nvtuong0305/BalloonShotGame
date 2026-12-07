using UnityEngine;

public sealed class ArcadeSound : MonoBehaviour
{
    public enum Cue { Click, Pop, Escape, Result, Record, Combo }
    private const string MuteKey = "BalloonShot.Muted";
    private const string MusicKey = "BalloonShot.MusicVolume";
    private const string SfxKey = "BalloonShot.SfxVolume";
    private const int SampleRate = 22050;

    private static ArcadeSound player;
    private AudioSource voice;
    private AudioSource music;
    private AudioClip[] clips;
    private float nextPop;

    public static bool Muted => PlayerPrefs.GetInt(MuteKey) == 1;
    public static float MusicVolume => PlayerPrefs.GetFloat(MusicKey, 0.4f);
    public static float SfxVolume => PlayerPrefs.GetFloat(SfxKey, 0.8f);

    public static void SetMuted(bool muted)
    {
        PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        if (player == null) return;
        player.music.mute = muted;
        if (muted) player.voice.Stop();
    }

    public static void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat(MusicKey, volume);
        PlayerPrefs.Save();
        if (player != null) player.music.volume = 0.25f * volume;
    }

    public static void SetSfxVolume(float volume)
    {
        PlayerPrefs.SetFloat(SfxKey, volume);
        PlayerPrefs.Save();
        if (player != null) player.voice.volume = 0.52f * volume;
    }

    public static void StartMusic()
    {
        if (player != null) return;
        GameObject root = new GameObject("Balloon Shot Audio");
        player = root.AddComponent<ArcadeSound>();
        DontDestroyOnLoad(root);
        player.Initialize();
    }

    public static void PlayPop(int combo)
    {
        if (Muted) return;
        StartMusic();
        if (Time.unscaledTime < player.nextPop) return;
        player.nextPop = Time.unscaledTime + 0.065f;
        player.voice.pitch = combo % 4 == 0 ? 1f : 0.92f + (combo % 3) * 0.12f;
        player.voice.PlayOneShot(player.clips[(int)(combo % 4 == 0 ? Cue.Combo : Cue.Pop)]);
    }

    public static void Play(Cue cue)
    {
        if (Muted) return;
        StartMusic();
        if (cue == Cue.Record || cue == Cue.Result) player.voice.Stop();
        player.voice.pitch = 1f;
        player.voice.PlayOneShot(player.clips[(int)cue]);
    }

    private void Initialize()
    {
        voice = gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.volume = 0.52f * SfxVolume;
        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.volume = 0.25f * MusicVolume;
        music.mute = Muted;
        music.clip = MakeMusic();
        clips = new[]
        {
            Tone("Click", 0.08f, 550, 880, 0.04f),
            Tone("Pop", 0.17f, 900, 190, 0.54f),
            Tone("Escape", 0.16f, 420, 230, 0.06f),
            Tone("Round over", 0.48f, 524, 175, 0.05f),
            Tone("New record", 0.62f, 392, 1047, 0.03f),
            Tone("Combo", 0.18f, 660, 1140, 0.1f)
        };
        music.Play();
    }

    private static AudioClip MakeMusic()
    {
        int[] melody = { 72, 76, 79, 76, 74, 77, 81, 77, 76, 79, 84, 79, 74, 77, 79, 71 };
        int[] bass = { 48, 53, 52, 55 };
        int beat = Mathf.RoundToInt(SampleRate * 0.31f);
        float[] samples = new float[melody.Length * beat];
        for (int note = 0; note < melody.Length; note++)
        {
            float high = Frequency(melody[note]);
            float low = Frequency(bass[note / 4]);
            for (int i = 0; i < beat; i++)
            {
                float time = (float)i / SampleRate;
                float t = (float)i / beat;
                float envelope = Mathf.Min(1, t * 20) * (1 - t) * (1 - t);
                samples[note * beat + i] = envelope * (0.24f * Mathf.Sin(2 * Mathf.PI * high * time)
                    + 0.17f * Mathf.Sin(2 * Mathf.PI * low * time));
            }
        }
        return Clip("Balloon Shot loop", samples);
    }

    private static float Frequency(int midi) => 440f * Mathf.Pow(2, (midi - 69) / 12f);

    private static AudioClip Tone(string title, float duration, float from, float to, float noise)
    {
        float[] samples = new float[Mathf.CeilToInt(SampleRate * duration)];
        System.Random random = new System.Random(405);
        float phase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / (samples.Length - 1);
            phase += 2 * Mathf.PI * Mathf.Lerp(from, to, t) / SampleRate;
            float envelope = Mathf.Min(t * 50, 1) * (1 - t) * (1 - t);
            float grain = (float)random.NextDouble() * 2 - 1;
            samples[i] = Mathf.Lerp(Mathf.Sin(phase), grain, noise * (1 - t)) * envelope * 0.6f;
        }
        return Clip(title, samples);
    }

    private static AudioClip Clip(string title, float[] samples)
    {
        AudioClip clip = AudioClip.Create(title, samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
