using UnityEngine;
using System.Diagnostics;

public class AltF4Block : MonoBehaviour
{
    public static AltF4Block Instance;
    private bool allowExit = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Application.wantsToQuit += BlockClose;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private bool BlockClose()
    {
        if (allowExit)
        {
            return true;
        }
        return false;
    }

    public void Exitgame()
    {
        allowExit = true;
        Application.wantsToQuit -= BlockClose;
        Process.GetCurrentProcess().Kill();
    }
}