using UnityEngine;

public static class VRInteractionActions
{
    public static void HandleVoiceCommand(string command)
{
    Debug.Log($"VR Tester received command: {command}");
    // central list of all supported commands
    string[] supportedCommands = new[]
    {
        "generate <type>",
        "select <index|name>",
        "move left",
        "move right",
        "move up",
        "move down",
        "menu",
        "reset",
        "help",
        "commands",
        "objects"
    };

    // basic help/commands query handling
    if (command == "help" || command == "commands")
    {
        Debug.Log("Supported commands:\n - " + string.Join("\n - ", supportedCommands));
        return;
    }
    if (command.StartsWith("generate "))
    {
        string type = command.Substring("generate ".Length);
        VRObjectFactory.GenerateObject(type);
        return;
    }

    if (command == "objects")
    {
        VRObjectFactory.ListAllObjects();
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
            VRObjectFactory.MoveObjectLeft();
            break;
        case "move right":
            VRObjectFactory.MoveObjectRight();
            break;
        case "move up":
            VRObjectFactory.MoveObjectUp();
            break;
        case "move down":
            VRObjectFactory.MoveObjectDown();
            break;
        case "menu":
            ToggleMenu();
            break;
        case "reset":
            ResetTestObjects();
            break;
        default:
            Debug.Log($"Unknown command: {command}");
            break;
    }
}

    public static void ToggleMenu()
    {
        GameObject menu = GameObject.Find("VRMenu");
        if (menu == null)
        {
            menu = GameObject.CreatePrimitive(PrimitiveType.Cube);
            menu.transform.position = new Vector3(0, 2f, 3f);
            menu.transform.localScale = new Vector3(2f, 1f, 0.1f);
            menu.name = "VRMenu";
            menu.GetComponent<Renderer>().material.color = Color.blue;
            Debug.Log("Created test menu");
        }
        else
        {
            menu.SetActive(!menu.activeSelf);
            Debug.Log($"Toggled menu visibility: {menu.activeSelf}");
        }
    }

    public static void ResetTestObjects()
    {
        GameObject[] testObjects = GameObject.FindGameObjectsWithTag("Untagged");
        int destroyedCount = 0;

        foreach (GameObject obj in testObjects)
        {
            if (obj.name.Contains("VoiceSpawned") || obj.name.Contains("TestSphere") || obj.name == "VRMenu")
            {
                GameObject.Destroy(obj);
                destroyedCount++;
            }
        }

        Debug.Log($"Reset: Destroyed {destroyedCount} test objects");
    }
}
