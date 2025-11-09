using UnityEngine;

public class MaintainAspectRatio : MonoBehaviour
{
    public Camera cameraEins;
    public Camera cameraZwei;
    public Camera cameraGesamt;
    void Start()
    {
        SetCameraViewport();
    }

    void SetCameraViewport()
    {
        float targetAspect = 16.0f / 9.0f;
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1.0f)
        {
            // Schwarze Balken oben und unten
            cameraEins.rect = new Rect(0, (1.0f - scaleHeight) / 2.0f, 0.5f, scaleHeight);
            cameraZwei.rect = new Rect(0.5f, (1.0f - scaleHeight) / 2.0f, 0.5f, scaleHeight);
            cameraGesamt.rect = new Rect(0.42f, (1-scaleHeight)*0.5f, 0.16f, 0.16f * windowAspect);
        }
        else
        {
            // Schwarze Balken links und rechts
            float scaleWidth = 1.0f / scaleHeight;
            cameraEins.rect = new Rect((1.0f - scaleWidth) / 2.0f, 0, scaleWidth / 2.0f, 1.0f);
            cameraZwei.rect = new Rect(0.5f, 0, scaleWidth / 2.0f, 1.0f);
            cameraGesamt.rect = new Rect((1-0.28f/windowAspect)/2, 0, 0.28f/windowAspect, 0.28f);
        }
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            SetCameraViewport();
        }
    }

    private int lastWidth, lastHeight;

    /*void OnApplicationQuit()
    {
        Application.Quit();
        System.Diagnostics.Process.GetCurrentProcess().Kill();
    }*/

}