using System.Collections.Generic;
using UnityEngine;

public static class VRObjectFactory
{
    // Lista wszystkich wygenerowanych obiektów
    private static List<GameObject> generatedObjects = new List<GameObject>();

    // Aktualnie wybrany obiekt (domyślnie ostatni wygenerowany)
    private static GameObject selectedObject;

    public static void GenerateObject(string type)
    {
        GameObject obj = null;

        switch (type)
        {
            case "cube":
                obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                break;
            case "sphere":
                obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                break;
            case "capsule":
                obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                break;
            default:
                // If type is unknown, send prompt to Python service (via PythonConnector instance)
                try
                {
                    var connector = UnityEngine.Object.FindFirstObjectByType<PythonConnector>();
                    if (connector != null)
                    {
                        connector.StartCoroutine(connector.SendPromptToPython(type));
                        Debug.Log($"Sent prompt to Python for type: {type}");
                    }
                    else
                    {
                        Debug.LogWarning("No PythonConnector instance found in scene to send prompt to.");
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Failed to send prompt to Python: {e.Message}");
                }
                return;
        }

        obj.transform.position = new Vector3(0, 1.5f, 2f);
        obj.name = $"Generated {type}";
        obj.AddComponent<Rigidbody>();
        obj.GetComponent<Renderer>().material.color = Color.green;
        
        generatedObjects.Add(obj);
        selectedObject = obj;
        Debug.Log($"Generated object: {type}");
    }
    //Przeciążanie funkcji
    //Zmiana wybranego obiektu po indeksie
    public static void SelectObject(int index)
    {
        if (index >= 0 && index < generatedObjects.Count)
        {
            selectedObject = generatedObjects[index];
            Debug.Log($"Selected object: {selectedObject.name}");
        }
        else
        {
            Debug.LogWarning($"Invalid object index: {index}");
        }
    }

    //Zmiana wybranego obiektu po nazwie
    public static void SelectObject(string name)
    {
        GameObject obj = generatedObjects.Find(o => o.name == name);
        if (obj != null)
        {
            selectedObject = obj;
            Debug.Log($"Selected object: {selectedObject.name}");
        }
        else
        {
            Debug.LogWarning($"Object {name} not found in list");
        }
    }

    // Wyświetla wszystkie wygenerowane obiekty w konsoli i zwraca tablicę ich nazw
    public static string[] ListAllObjects()
    {
        if (generatedObjects == null || generatedObjects.Count == 0)
        {
            Debug.Log("No generated objects.");
            return new string[0];
        }

        Debug.Log($"Listing {generatedObjects.Count} generated objects:");
        string[] names = new string[generatedObjects.Count];
        for (int i = 0; i < generatedObjects.Count; i++)
        {
            var obj = generatedObjects[i];
            string entry = (obj != null) ? $"[{i}] {obj.name}" : $"[{i}] <null>";
            names[i] = entry;
            Debug.Log(entry);
        }

        return names;
    }

    //Funkcja przesuwania obiektu w lewo
    public static void MoveObjectLeft()
    {
        if (selectedObject != null)
        {
            selectedObject.transform.Translate(-20.0f, 0, 0);
            Debug.Log($"{selectedObject.name} moved left");
        }
        else
        {
            Debug.LogWarning($"Object {selectedObject.name} not found to move left");
        }
    }

    //Funkcja przesuwania obiektu w prawo
    public static void MoveObjectRight()
    {
        if (selectedObject != null)
        {
            selectedObject.transform.Translate(20.0f, 0, 0);
            Debug.Log($"{selectedObject.name} moved right");
        }
        else
        {
            Debug.LogWarning($"Object {selectedObject.name} not found to move right");
        }
    }
    

    //Funkcja przesuwania obiektu w górę
    public static void MoveObjectUp()
    {
        if (selectedObject != null)
        {
            selectedObject.transform.Translate(0, 20.0f, 0);
            Debug.Log($"{selectedObject.name} moved up");
        }
        else
        {
            Debug.LogWarning($"Object {selectedObject.name} not found to move up");
        }
    }

    //Funkcja przesuwania obiektu w dół
    public static void MoveObjectDown()
    {
        if (selectedObject != null)
        {
            selectedObject.transform.Translate(0, -20.0f, 0);
            Debug.Log($"{selectedObject.name} moved down");
        }
        else
        {
            Debug.LogWarning($"Object {selectedObject.name} not found to move down");
        }
    }

    

// TODO: ADD next commends

}
