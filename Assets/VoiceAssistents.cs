using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;

public class VoiceAssistant : MonoBehaviour
{
    [Header("API")]
    public string openRouterApiKey = "openRouterApiKey";
    public string sttApiUrl = "YOUR_STT_API_URL";
    public string ttsApiUrl = "YOUR_TTS_API_URL";

    private AudioClip recordedClip;
    private string micName;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone found!");
            return;
        }

        micName = Microphone.devices[0];

        StartCoroutine(ListenLoop());
    }

    // =========================
    // MAIN LOOP
    // =========================
    IEnumerator ListenLoop()
    {
        while (true)
        {
            yield return StartCoroutine(RecordAudio(3));

            byte[] wavData = WavUtility.FromAudioClip(recordedClip);

            string text = "";
            yield return StartCoroutine(STTRequest(wavData, result => text = result));

            if (string.IsNullOrEmpty(text)) continue;

            Debug.Log("Heard: " + text);

            if (text.ToLower().Contains("���������"))
            {
                Debug.Log("Wake word detected");

                yield return StartCoroutine(RecordAudio(5));
                wavData = WavUtility.FromAudioClip(recordedClip);

                string command = "";
                yield return StartCoroutine(STTRequest(wavData, result => command = result));

                Debug.Log("Command: " + command);

                string response = "";
                yield return StartCoroutine(SendToLLM(command, result => response = result));

                Debug.Log("AI: " + response);

                AudioClip voice = null;
                yield return StartCoroutine(TTSRequest(response, result => voice = result));

                if (voice != null)
                {
                    audioSource.clip = voice;
                    audioSource.Play();
                }
            }
        }
    }

    // =========================
    // RECORD AUDIO
    // =========================
    IEnumerator RecordAudio(int duration)
    {
        recordedClip = Microphone.Start(micName, false, duration, 44100);
        yield return new WaitForSeconds(duration);
        Microphone.End(micName);
    }

    // =========================
    // STT
    // =========================
    IEnumerator STTRequest(byte[] audioData, System.Action<string> callback)
    {
        UnityWebRequest request = new UnityWebRequest(sttApiUrl, "POST");

        request.uploadHandler = new UploadHandlerRaw(audioData);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "audio/wav");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("STT Error: " + request.error);
            callback("");
        }
        else
        {
            callback(request.downloadHandler.text);
        }
    }

    // =========================
    // LLM (OpenRouter)
    // =========================
    IEnumerator SendToLLM(string userText, System.Action<string> callback)
    {
        string url = "https://openrouter.ai/api/v1/chat/completions";

        LLMRequest data = new LLMRequest(userText);
        string json = JsonUtility.ToJson(data);

        UnityWebRequest request = new UnityWebRequest(url, "POST");

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + openRouterApiKey);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("LLM Error: " + request.error);
            callback("");
        }
        else
        {
            string rawJson = request.downloadHandler.text;

            // ������� ������
            OpenRouterResponse response = JsonUtility.FromJson<OpenRouterResponse>(rawJson);

            if (response != null &&
                response.choices != null &&
                response.choices.Length > 0)
            {
                callback(response.choices[0].message.content);
            }
            else
            {
                Debug.LogError("Failed to parse LLM response");
                callback("");
            }
        }
    }

    // =========================
    // TTS
    // =========================
    IEnumerator TTSRequest(string text, System.Action<AudioClip> callback)
    {
        UnityWebRequest request = new UnityWebRequest(ttsApiUrl, "POST");

        byte[] bodyRaw = Encoding.UTF8.GetBytes(text);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerAudioClip(ttsApiUrl, AudioType.MPEG);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("TTS Error: " + request.error);
            callback(null);
        }
        else
        {
            callback(DownloadHandlerAudioClip.GetContent(request));
        }
    }
}

//////////////////////////////////////////////////////////
// DATA CLASSES
//////////////////////////////////////////////////////////

[System.Serializable]
public class LLMRequest
{
    public string model = "nvidia/nemotron-3-super-120b-a12b:free";
    public Message[] messages;

    public LLMRequest(string userText)
    {
        messages = new Message[]
        {
            new Message("user", userText)
        };
    }
}

[System.Serializable]
public class Message
{
    public string role;
    public string content;

    public Message(string role, string content)
    {
        this.role = role;
        this.content = content;
    }
}

//////////////////////////////////////////////////////////
// RESPONSE PARSING
//////////////////////////////////////////////////////////

[System.Serializable]
public class OpenRouterResponse
{
    public Choice[] choices;
}

[System.Serializable]
public class Choice
{
    public Message message;
}