using UnityEngine;
using UnityEngine.Windows.Speech;
using System.Collections;
using TMPro;
using System;
using UnityEngine.InputSystem;
using System.Linq;
using UnityEngine.UI;

public class VRSpeechManager : MonoBehaviour
{
    [Header("Speech Recognition Settings")]
    public ConfidenceLevel confidence = ConfidenceLevel.Medium;
    public float timeout = 5f;

    [Header("UI References")]
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI commandText;
    public GameObject voiceIndicator;

    [Header("Input System Actions")]
    public InputActionReference keyboardTestAction;
    public InputActionAsset inputActions;

    // Speech recognition components
    private DictationRecognizer dictationRecognizer;
    private bool isUsingDictation = false;
    private bool speechSupported = false;

    // Events for other scripts to listen to
    public System.Action<string> OnVoiceCommandDetected;
    public System.Action<string> OnDictationDetected;

    void Start()
    {
        CheckSpeechSupport();
        SetupUI();

        // If device supports speech, hide the text input; otherwise initialize text input
        if (speechSupported)
        {
            if (SupportsUnityDictation())
            {
                SetupDictationRecognition();
            }
            else
            {
                UpdateStatus("Speech available on device — use platform recognizer");
            }

        }
        else
        {
            var textInput = FindFirstObjectByType<VRTextCommandInput>();
            if (textInput != null)
            {
                textInput.Initialize(this);
            }
            UpdateStatus("Speech not available — using text input");
        }
    }

    void CheckSpeechSupport()
    {
        #if UNITY_STANDALONE_WIN || UNITY_WSA
        speechSupported = true;
        Debug.Log("Speech recognition should be supported on this platform");
        #elif UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            
            using (var speechClass = new AndroidJavaClass("android.speech.SpeechRecognizer"))
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                bool available = speechClass.CallStatic<bool>("isRecognitionAvailable", activity);
                speechSupported = available;
                Debug.Log($"Android speech recognition available: {available}");
                if (available)
                {
                    RequestMicrophonePermissionIfNeeded();
                }
            }
        }
        catch (Exception e)
        {
            speechSupported = false;
            Debug.LogWarning($"Android speech recognition check failed: {e.Message}");
        }
        #else
        speechSupported = false;
        Debug.LogWarning("Speech recognition via DictationRecognizer not supported on this platform. Use platform-specific/third-party solution.");
        #endif
    }

    private bool SupportsUnityDictation()
    {
        #if UNITY_STANDALONE_WIN || UNITY_WSA
        return true;
        #else
        return false;
        #endif
    }

    private void RequestMicrophonePermissionIfNeeded()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.RECORD_AUDIO"))
        {
            UnityEngine.Android.Permission.RequestUserPermission("android.permission.RECORD_AUDIO");
            UpdateStatus("Requesting microphone permission...");
        }
#endif
    }

    void InitializeSpeechRecognition()
    {
        try
        {
            if (speechSupported)
            {
                SetupDictationRecognition();
                UpdateStatus("Speech Recognition: Ready - Say a command");
            }
            else
            {
                UpdateStatus("Speech not supported on this platform");
                Debug.LogWarning("Speech recognition not supported");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Speech recognition failed: {e.Message}");
            UpdateStatus("Speech recognition failed");
        }
    }

    void SetupDictationRecognition()
    {
    if (!speechSupported)
    {
        Debug.LogWarning("Dictation not available on this platform");
        return;
    }

    try
    {
        dictationRecognizer = new DictationRecognizer();
        dictationRecognizer.DictationResult += OnDictationSuccess;
        dictationRecognizer.DictationHypothesis += OnDictationHypothesis;
        dictationRecognizer.DictationComplete += OnDictationComplete;
        dictationRecognizer.DictationError += OnDictationError;
        dictationRecognizer.Start();

        isUsingDictation = true;
        UpdateStatus("Dictation Mode - Speak freely");
    }
    catch (Exception e)
    {
            Debug.LogError($"Dictation setup failed: {e.Message}");
            UpdateStatus("Dictation setup failed");

            // If dictation can't be started even though platform reported support,
            // fall back to text input so user can still enter commands.
            speechSupported = false;
            isUsingDictation = false;
            FallbackToTextInput($"Dictation setup failed: {e.Message}");
    }
    }

        // Ensure VR text input is initialized and visible so user can use keyboard as fallback
    private void FallbackToTextInput(string reason)
        {
            Debug.LogWarning($"Falling back to text input: {reason}");
            UpdateStatus("Using text input (fallback)");

            var textInput = FindFirstObjectByType<VRTextCommandInput>();
            if (textInput != null)
            {
                textInput.Initialize(this);
                if (textInput.commandInput != null)
                    textInput.commandInput.gameObject.SetActive(true);
            }
            else
            {
                Debug.LogWarning("VRTextCommandInput not found in scene to fall back to.");
            }
        }


    private float ConfidenceLevelToFloat(ConfidenceLevel level)
    {
        switch (level)
        {
            case ConfidenceLevel.High: return 1.0f;
            case ConfidenceLevel.Medium: return 0.7f;
            case ConfidenceLevel.Low: return 0.4f;
            case ConfidenceLevel.Rejected: return 0.1f;
            default: return 0.5f;
        }
    }

    private void OnDictationSuccess(string text, ConfidenceLevel confidenceLevel)
    {
    Debug.Log($"Dictation: {text}");
    commandText.text = $"You said: {text}";
    OnDictationDetected?.Invoke(text);

    string[] words = text.ToLower().Split(' ');
    if (words.Length >= 2 && words[0] == "generate")
    {
        string argument = string.Join(" ", words.Skip(1));
        OnVoiceCommandDetected?.Invoke($"generate:{argument}");
    }
    else
    {
        OnVoiceCommandDetected?.Invoke(text.ToLower());
    }
    }


    private void OnDictationHypothesis(string text)
    {
        if (commandText != null)
            commandText.text = $"Listening...: {text}";
    }

    private void OnDictationComplete(DictationCompletionCause cause)
{
    Debug.Log($"Dictation completed: {cause}");
    if (cause != DictationCompletionCause.Complete)
    {
        UpdateStatus($"Dictation ended: {cause}");
    }

    SetupDictationRecognition();
}

private void OnDictationError(string error, int hresult)
{
    Debug.LogError($"Dictation error: {error}");
    UpdateStatus($"Error: {error}");

    SetupDictationRecognition();
}


    // PUBLIC METHOD: Allows other scripts to simulate voice commands
    public void TriggerVoiceCommand(string command)
    {
        Debug.Log($"Programmatically triggering command: {command}");

        if (commandText != null)
            commandText.text = $"Programmatic: {command}";

        if (voiceIndicator != null)
            StartCoroutine(ShowVoiceIndicator());

        VRInteractionActions.HandleVoiceCommand(command);

        OnVoiceCommandDetected?.Invoke(command);
    }

    void UpdateStatus(string message)
    {
        Debug.Log($"Status: {message}");
        if (statusText != null)
            statusText.text = message;
    }

    void SetupUI()
    {
        if (statusText != null)
            statusText.text = "Initializing speech recognition...";
        
        if (commandText != null)
            commandText.text = "Waiting for commands...";
        
        if (voiceIndicator != null)
            voiceIndicator.SetActive(false);
    }

    IEnumerator ShowVoiceIndicator()
    {
        if (voiceIndicator != null)
        {
            voiceIndicator.SetActive(true);
            yield return new WaitForSeconds(1f);
            voiceIndicator.SetActive(false);
        }
    }

    

}