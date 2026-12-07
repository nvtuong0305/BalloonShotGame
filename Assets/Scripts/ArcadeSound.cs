using UnityEngine;

public sealed class ArcadeSound : MonoBehaviour
{
    public enum Cue { Click, Pop, Escape, Result }
    private const string MuteKey = "BalloonShot.Muted";
    private const int SampleRate = 22050;
    private static ArcadeSound player;
    private AudioSource voice;
    private AudioClip[] clips;
    private float nextPop;

    public static bool Muted => PlayerPrefs.GetInt(MuteKey) == 1;

    public static void SetMuted(bool muted)
    {
        PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
        PlayerPrefs.Save();
        if (muted && player != null) player.voice.Stop();
    }

    public static void Play(Cue cue)
    {
        if (Muted) return;
        if (player == null)
        {
            GameObject root = new GameObject("Balloon Shot Audio");
            player = root.AddComponent<ArcadeSound>();
            DontDestroyOnLoad(root);
            player.Initialize();
        }

        if (cue == Cue.Pop)
        {
            if (Time.unscaledTime < player.nextPop) return;
            player.nextPop = Time.unscaledTime + 0.065f;
        }
        else if (cue == Cue.Result)
        {
            player.voice.Stop();
        }

        player.voice.PlayOneShot(player.clips[(int)cue]);
    }

    private void Initialize()
    {
        voice = gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.volume = 0.42f;
        clips = new[]
        {
            Tone("Click", 0.08f, 550, 880, 0.04f),
            Tone("Pop", 0.17f, 900, 190, 0.54f),
            Tone("Escape", 0.16f, 420, 230, 0.06f),
            Tone("Round over", 0.48f, 524, 175, 0.05f)
        };
    }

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
        AudioClip clip = AudioClip.Create(title, samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
