using UnityEngine;

public class RuntimeProbe : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("Native runtime initialized");
        Debug.Log("Unity: " + Application.unityVersion);
        Debug.Log("Platform: " + Application.platform);
        Debug.Log("CPU: " + SystemInfo.processorType);
        Debug.Log("GPU: " + SystemInfo.graphicsDeviceName);

        Application.Quit(0);
    }
}
