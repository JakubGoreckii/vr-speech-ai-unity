using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using UnityEngine;

public class PythonServerManager : MonoBehaviour
{
    private Process pythonProcess;

    void Start()
    {
        UnityEngine.Debug.Log("[INFO] Sprawdzam serwer Flask...");

        if (!IsServerRunning("127.0.0.1", 5000))
        {
            UnityEngine.Debug.Log("[INFO] Serwer nie dzia³a — uruchamiam Pythona...");
            StartPythonServer();
        }
        else
        {
            UnityEngine.Debug.LogWarning("[INFO] Port 5000 ju¿ zajêty — mo¿liwe, ¿e serwer dzia³a.");
        }
    }

    private void StartPythonServer()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string pythonRoot = Path.Combine(localAppData, "Programs", "Python");

        string pythonPath = null;

        if (Directory.Exists(pythonRoot))
        {
            string[] pythonDirs = Directory.GetDirectories(pythonRoot, "Python3*");

            if (pythonDirs.Length > 0)
            {
                string selected = pythonDirs[0];
                pythonPath = Path.Combine(selected, "python.exe");
            }
        }

        if (pythonPath == null || !File.Exists(pythonPath))
        {
            UnityEngine.Debug.LogError("Nie znaleziono python.exe w standardowej lokalizacji!");
        }
        else
        {
            UnityEngine.Debug.Log("Znaleziono Python: " + pythonPath);
        }

        string scriptPath = Path.Combine(Application.streamingAssetsPath, "dummy.py");

        if (!File.Exists(pythonPath))
        {
            UnityEngine.Debug.LogError("[ERROR] Nie znaleziono Pythona pod: " + pythonPath);
            return;
        }

        if (!File.Exists(scriptPath))
        {
            UnityEngine.Debug.LogError("[ERROR] Nie znaleziono skryptu: " + scriptPath);
            return;
        }

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = pythonPath,
                Arguments = $"\"{scriptPath}\"",
                UseShellExecute = true,
                CreateNoWindow = false,  //false, ¿eby by³o widaæ okno
                WorkingDirectory = Path.GetDirectoryName(scriptPath)
            };





            pythonProcess = new Process();
            pythonProcess.StartInfo = psi;

            pythonProcess.OutputDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    UnityEngine.Debug.Log("[PYTHON] " + e.Data);
            };
            pythonProcess.ErrorDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    UnityEngine.Debug.LogError("[PYTHON ERR] " + e.Data);
            };

            pythonProcess.Start();
            pythonProcess.BeginOutputReadLine();
            pythonProcess.BeginErrorReadLine();

            UnityEngine.Debug.Log("[INFO] Serwer Python uruchomiony przez Unity!");
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError("[EXCEPTION] " + ex.Message);
        }
    }

    private bool IsServerRunning(string host, int port)
    {
        try
        {
            using (var client = new TcpClient())
            {
                var result = client.BeginConnect(host, port, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(200));
                return success && client.Connected;
            }
        }
        catch
        {
            return false;
        }
    }

    void OnApplicationQuit()
    {
        if (pythonProcess != null && !pythonProcess.HasExited)
        {
            pythonProcess.Kill();
            pythonProcess.Dispose();
        }
    }
}
