// This file is for documentation only and should not be compiled.

#if false
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// VR Interaction Tester
/// Nie wspierany - wyłącznie do dokumentacji
/// </summary>

public class VRInteractionTester : MonoBehaviour
{
    private VRSpeechManager speechManager;

    // Input System Actions
    private InputAction testMenuAction;
    private InputAction testGrabAction;
    private InputAction testResetAction;
    private InputAction testHelpAction;

    void Start()
    {
        speechManager = FindFirstObjectByType<VRSpeechManager>();
        if (speechManager != null)
        {
            speechManager.OnVoiceCommandDetected += HandleVoiceCommand;
            Debug.Log("VR Interaction Tester started - listening for voice commands");
        }
        else
        {
            Debug.LogError("VRSpeechManager not found in scene!");
        }

        SetupInputSystem();

        FindFirstObjectByType<VRSpeechManager>().TriggerVoiceCommand("menu");
    }

    void SetupInputSystem()
    {
        // Create test actions
        testMenuAction = new InputAction("TestMenu", InputActionType.Button, "<Keyboard>/m");
        testGrabAction = new InputAction("TestGrab", InputActionType.Button, "<Keyboard>/g");
        testResetAction = new InputAction("TestReset", InputActionType.Button, "<Keyboard>/r");
        testHelpAction = new InputAction("TestHelp", InputActionType.Button, "<Keyboard>/h");

        // Enable actions
        testMenuAction.Enable();
        testGrabAction.Enable();
        testResetAction.Enable();
        testHelpAction.Enable();
    }

    void HandleVoiceCommand(string command)
    {
        Debug.Log($"VR Tester received command: {command}");

        if (command.StartsWith("generate "))
        {
            string type = command.Substring("generate ".Length);
            VRObjectFactory.GenerateObject(type);
            return;
        }
        
        if (command.StartsWith("select "))
        {
            string arg = command.Substring("select ".Length);
            if (int.TryParse(arg, out int index))
            {
                VRObjectFactory.SelectObject(index);
            }
            else
            {
                VRObjectFactory.SelectObject(arg);
            }
            return;
        }

        switch (command)
        {
            case "move left":
                VRObjectFactory.MoveObjectLeft("Generated_cube"); // lub inny obiekt
                break;
            case "move right":
                VRObjectFactory.MoveObjectRight("Generated_cube");
                break;
            case "move up":
                VRObjectFactory.MoveObjectUp("Generated_cube");
                break;
            case "move down":
                VRObjectFactory.MoveObjectDown("Generated_cube");
                break;
            case "menu":
                VRInteractionActions.ToggleMenu();
                break;
            case "reset":
                VRInteractionActions.ResetTestObjects();
                break;
            default:
                Debug.Log($"Unknown command: {command}");
                break;
        }
    }


    void Update()
    {
        // Use Input System for test input - NOW USING TriggerVoiceCommand
        if (testMenuAction.triggered)
        {
            speechManager?.TriggerVoiceCommand("menu");
        }
        if (testGrabAction.triggered)
        {
            speechManager?.TriggerVoiceCommand("grab");
        }
        if (testResetAction.triggered)
        {
            speechManager?.TriggerVoiceCommand("reset");
        }
        if (testHelpAction.triggered)
        {
            speechManager?.TriggerVoiceCommand("help");
        }
    }

    void OnDestroy()
    {
        if (speechManager != null)
        {
            speechManager.OnVoiceCommandDetected -= HandleVoiceCommand;
        }

        // Dispose Input System actions
        testMenuAction?.Dispose();
        testGrabAction?.Dispose();
        testResetAction?.Dispose();
        testHelpAction?.Dispose();
    }

}
#endif