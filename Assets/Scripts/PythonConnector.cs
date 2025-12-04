using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.IO;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class PythonConnector : MonoBehaviour
{
    public TMP_InputField inputField;
    public TMP_Text outputText;

    private string currentTaskID = null;
    private bool animating = false;

    public Image spinnerImage;
    private bool spinningUI = false;

    public void SendPrompt()
    {
        string prompt = inputField.text.Trim();

        if (string.IsNullOrEmpty(prompt))
        {
            outputText.text = "Podaj nazwę obiektu.";
            return;
        }

        StartCoroutine(SendPromptToPython(prompt));
    }

    public IEnumerator SendPromptToPython(string prompt)
    {
        string url = "http://127.0.0.1:5000/prompt";
        string jsonData = JsonUtility.ToJson(new PromptData(prompt));

        Debug.Log($"Received prompt for Python: {prompt}");

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(jsonData));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                outputText.text = "Błąd połączenia: " + request.error;
                yield break;
            }

            PythonStartResponse resp = JsonUtility.FromJson<PythonStartResponse>(request.downloadHandler.text);

            currentTaskID = resp.task_id;

            spinningUI = true;
            spinnerImage.gameObject.SetActive(true);
            StartCoroutine(SpinUI());

            animating = true;
            StartCoroutine(AnimateGeneratingText());

            StartCoroutine(CheckStatusLoop());
        }
    }

    IEnumerator CheckStatusLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);

            string url = $"http://127.0.0.1:5000/status/{currentTaskID}";

            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    outputText.text = "Błąd statusu: " + request.error;
                    yield break;
                }

                PythonStatusResponse resp = JsonUtility.FromJson<PythonStatusResponse>(request.downloadHandler.text);

                if (resp.status == "pending")
                {
                    outputText.text = "Generowanie";
                }
                else if (resp.status.StartsWith("error"))
                {
                    spinningUI = false;
                    spinnerImage.gameObject.SetActive(false);

                    animating = false;

                    outputText.text = "Błąd generowania!";
                    yield break;
                }
                else if (resp.status == "done")
                {
                    spinningUI = false;
                    spinnerImage.gameObject.SetActive(false);

                    animating = false;

                    outputText.text = "Model gotowy. Pobieranie...";
                    StartCoroutine(DownloadModel());
                    yield break;
                }
            }
        }
    }

    IEnumerator DownloadModel()
    {
        string url = $"http://127.0.0.1:5000/download/{currentTaskID}";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                outputText.text = "Błąd pobierania: " + request.error;
                yield break;
            }

            byte[] fileData = request.downloadHandler.data;

            string folder = Path.Combine(Application.dataPath, "Downloaded");
            Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, currentTaskID + ".obj");
            File.WriteAllBytes(filePath, fileData);

        #if UNITY_EDITOR
                    AssetDatabase.Refresh();
                    string assetPath = "Assets/Downloaded/" + currentTaskID + ".obj";
                    GameObject loaded = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

                    if (loaded != null)
                    {
                            GameObject instance = Instantiate(
                            loaded,
                            Vector3.zero,
                            Quaternion.Euler(-90f, 0f, 200f)
                        );

                        // ANIMACJA SPAWNU
                        SpawnAnimator anim = instance.AddComponent<SpawnAnimator>();
                        anim.finalPosition = new Vector3(0f, 3f, 0f);
                        anim.riseHeight = 3f;
                        anim.duration = 4f;
                        anim.Play();

                        outputText.text = "Załadowano obiekt (oryginalne materiały zachowane)";
                    }
                    else
                    {
                        outputText.text = "Zapisano, ale nie można załadować OBJ.";
                    }
        #else
            outputText.text = "Pobrano OBJ (import tylko w edytorze).";
        #endif

        }
    }

    IEnumerator AnimateGeneratingText()
    {
        string baseText = "generowanie";
        int dotCount = 0;

        while (animating)
        {
            outputText.text = baseText + new string('.', dotCount);
            dotCount = (dotCount + 1) % 4;

            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator SpinUI()
    {
        while (spinningUI)
        {
            spinnerImage.transform.Rotate(new Vector3(0, 0, -200f) * Time.deltaTime);
            yield return null;
        }
    }

    [System.Serializable]
    public class PromptData { public string prompt; public PromptData(string p) { prompt = p; } }
    [System.Serializable]
    public class PythonStartResponse { public string task_id; public string status; }
    [System.Serializable]
    public class PythonStatusResponse { public string status; }
}
