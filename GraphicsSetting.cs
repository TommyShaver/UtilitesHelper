using UnityEngine;

public class GraphicsSetting : MonoBehaviour
{
    public static GraphicsSetting instance { get; private set; }

    [SerializeField, TextArea] private string displayLog;
    [SerializeField] bool settingFirstLoad;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        //Grab screen info-----------------------
        InitDisplayInfo();
    }
    private void Start()
    {
        if (settingFirstLoad)
            LoadScreenDefault();
        else
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;    
    }

    private void InitDisplayInfo()
    {
        int screenCount = Display.displays.Length;
        string gpu = SystemInfo.graphicsDeviceName;
        Debug.Log($"GPU: {gpu}");
        Debug.Log($"Number of connected screens: {screenCount}");

        displayLog = $"GPU: {gpu}, Screens: {screenCount}" +
                     (screenCount == 1 ? " (Laptop may not report external screens)" : "");
    }

    private void LoadScreenDefault()
    {
        int width = 1920;
        int height = 1080;
        bool fullScreenSelect = true;
        Screen.SetResolution(width, height, fullScreenSelect);
    }

    public void LimitFrames(bool frameCap, int frameCount) =>
        Application.targetFrameRate = frameCap ? frameCount : -1;

    public void SetVSync(bool setVSync) =>
        QualitySettings.vSyncCount = setVSync ? 1 : 0;

    public void SwitchScreenModes(bool fullScreen) =>
        Screen.fullScreenMode = fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;


    //Need script for screen size


}
