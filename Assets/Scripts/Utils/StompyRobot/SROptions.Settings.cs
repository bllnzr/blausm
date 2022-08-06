using System;
using System.ComponentModel;

using UnityEngine;

public partial class SROptions
{

    [Category("Endpoint")]
    public void SwitchToDebug()
    {
        BuildConfig.Instance.Server = BuildConfig.Instance.DebugDefServer;
        BuildConfig.Instance.Version = BuildConfig.Instance.DebugDefVersion;

        MobileUtils
            .ShowNativeNotification(
                "Switched to Debug",
                "App will now quit - start again",
                "OK",
                Application.Quit);
    }

    [Category("Endpoint")]
    public void SwitchToProd()
    {
        BuildConfig.Instance.Server = BuildConfig.Instance.DefServer;
        BuildConfig.Instance.Version = BuildConfig.Instance.DefVersion;

        MobileUtils
            .ShowNativeNotification(
                "Switched to Debug",
                "App will now quit - start again",
                "OK",
                Application.Quit);
    }

    [Category("Recording")]
    public BuildConfig.NormalisationMode RecordingNormalisation
    {
        get => BuildConfig.Instance.RecordingNormalisation;
        set => BuildConfig.Instance.RecordingNormalisation = value;
    }

    [Category("Settings")]
    public String Server
    {
        get => BuildConfig.Instance.Server;
        set => BuildConfig.Instance.Server = value;
    }

    [Category("Settings")]
    public String Version
    {
        get => BuildConfig.Instance.Version;
        set => BuildConfig.Instance.Version = value;
    }

    [Category("Settings")]
    public void SaveSettings()
    {
        MobileUtils
            .ShowNativeNotification(
                "Settings Saved",
                "App will now quit - start again",
                "OK",
                Application.Quit);
    }

    [Category("Settings")]
    public void ResetEndpoint()
    {
        BuildConfig.Instance.ResetEndpoint();
        MobileUtils
            .ShowNativeNotification(
                "Settings reseted",
                "App will now quit - start again",
                "OK",
                Application.Quit);
    }

    [Category("Crashlytics")]
    public void ForceCrash()
    {
        throw new System.Exception("Crtashlytics test exception please ignore");
    }

    [Category("Facebook")]
    public void LogDummyPurchaseEvent()
    {
        // FBEvents.Instance.LogPurchaseEvent(0.0f);
    }

    [Category("Utils")]
    public void ClosePanel()
    {
        SRDebug.Instance.HideDebugPanel();
    }
}
