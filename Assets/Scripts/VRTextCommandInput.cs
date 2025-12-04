using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class VRTextCommandInput : MonoBehaviour
{
    public TMP_InputField commandInput;
    public Button sendButton;

    private VRSpeechManager speechManager;
    private bool initialized = false;

    void Start()
    {
        if (commandInput == null)
        {
            Debug.LogError("VRTextCommandInput: commandInput not assigned!");
            return;
        }

        var mgr = FindFirstObjectByType<VRSpeechManager>();
        if (mgr != null)
        {
            Initialize(mgr);
        }
    }

    void OnCommandSubmitted(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return;

        Debug.Log($"Text command entered: {text}");
        speechManager?.TriggerVoiceCommand(text.ToLower());
        commandInput.text = "";
    }

    public void Initialize(VRSpeechManager manager)
    {
        if (initialized) return;

        speechManager = manager;
        if (speechManager == null)
        {
            Debug.LogError("VRTextCommandInput: VRSpeechManager is null during Initialize");
        }

        if (commandInput != null)
        {
            commandInput.onSubmit.AddListener(OnCommandSubmitted);
        }

        initialized = true;
    }

    //Przycisk Toggle – pokazuje/chowa pole i przycisk wysyłania
    public void ToggleInputField()
    {
        if (commandInput != null)
        {
            bool newState = !commandInput.gameObject.activeSelf;
            commandInput.gameObject.SetActive(newState);

            if (sendButton != null)
                sendButton.gameObject.SetActive(newState);

            Debug.Log($"Command input active: {newState}");
        }
    }

    public void ToggleInputField(bool state)
    {
        if (commandInput != null)
        {
            
            commandInput.gameObject.SetActive(state);

            if (sendButton != null)
                sendButton.gameObject.SetActive(state);

            Debug.Log($"Command input active: {state}");
        }
    }

    //Przycisk Send – wysyła komendę
    public void SendCommand()
    {
        if (commandInput != null)
        {
            OnCommandSubmitted(commandInput.text);
        }
    }
}
