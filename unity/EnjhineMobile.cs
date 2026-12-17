// EnjhineMobile.cs - Unity (Android & iOS)
// Fitur: buka situs, share, salin tautan/teks, baca artikel (TTS Android).
// TTS di iOS perlu plugin native; di sini hanya Android yang memakai TextToSpeech.
using UnityEngine;

public class EnjhineMobile : MonoBehaviour
{
    public const string SiteUrl = "https://enjhine.xyz/";

    public void OpenSite() => Application.OpenURL(SiteUrl);

    public void CopyLink(string url = SiteUrl)
    {
        GUIUtility.systemCopyBuffer = url;
    }

    public void CopyText(string text)
    {
        GUIUtility.systemCopyBuffer = text;
    }

    // Share memakai Intent Android atau UIActivityViewController iOS lewat plugin.
    // Di sini fallback: buka WhatsApp/X dengan tautan.
    public void ShareWhatsApp(string title, string url = SiteUrl)
    {
        Application.OpenURL("https://wa.me/?text=" + UnityEngine.Networking.UnityWebRequest.EscapeURL(title + " " + url));
    }

    public void ShareX(string title, string url = SiteUrl)
    {
        Application.OpenURL("https://twitter.com/intent/tweet?url=" +
            UnityEngine.Networking.UnityWebRequest.EscapeURL(url) +
            "&text=" + UnityEngine.Networking.UnityWebRequest.EscapeURL(title));
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaObject _tts;

    public void InitTts()
    {
        var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
        _tts = new AndroidJavaObject("android.speech.tts.TextToSpeech", activity, null);
    }

    public void Speak(string text, string lang = "id-ID")
    {
        if (_tts == null) InitTts();
        var locale = new AndroidJavaObject("java.util.Locale", lang.Replace("-", "_"));
        _tts.Call<int>("setLanguage", locale);
        _tts.Call<int>("speak", text, 0, null, "enj");
    }

    public void StopSpeak()
    {
        _tts?.Call<int>("stop");
    }
#else
    public void Speak(string text, string lang = "id-ID") => Debug.Log("TTS hanya di Android build.");
    public void StopSpeak() { }
#endif
}
