using SRF;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SoundController : Singleton<SoundController>
{
    public enum Sounds
    {
        NONE = 0,
        BUTTON_CLICK = 1
    }

    [Serializable]
    public class ListWrapper
    {
        public List<AudioClip> Clips = new List<AudioClip>();
    }

    [HideInInspector]
    public List<ListWrapper> _AudioClipses = new List<ListWrapper>();

    [HideInInspector]
    public List<float> _SourcesBaseVolumes = new List<float>();

    public AudioSource[] _AudioSources;

    protected void OnEnable()
    {
        TinyTokenManager
            .Instance
            .Register<Msg.PlaySound>(this, PlaySound);
        TinyTokenManager
            .Instance
            .Register<Msg.Vibrate>(this, Vibrate);
    }

    protected void OnDisable()
    {
        TinyTokenManager
            .Instance
            .UnregisterAll(this);
    }

    private void PlaySound(Msg.PlaySound msg)
    {
        foreach (var audioSource in _AudioSources)
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(
                    _AudioClipses[(int)msg.Sound].Clips.RandomOrDefault(),
                    msg.Volume * _SourcesBaseVolumes[(int)msg.Sound]);
                break;
            }
    }

    public AudioSource PlayAudioClip(AudioClip audio, float volume)
    {
        foreach (var audioSource in _AudioSources)
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(audio, volume);

                JBiOSNative.UpdateAudioSession();

                return audioSource;
            }

        return null;
    }

    private void Vibrate(Msg.Vibrate msg)
    {
#if UNITY_STANDALONE
            return;        
#elif UNITY_IOS
            switch (msg.Type) {
                case Msg.Vibrate.VibrateType.ERROR:
                    if (Application.platform == RuntimePlatform.IPhonePlayer) {
                        //iOSHapticController.instance.TriggerNotificationError();
                    } else {
                        Handheld.Vibrate();
                    }
                    break;
                case Msg.Vibrate.VibrateType.HEAVY:
                    if (Application.platform == RuntimePlatform.IPhonePlayer) {
                        //iOSHapticController.instance.TriggerImpactHeavy();
                    } else {                    
                    }
                    break;
                case Msg.Vibrate.VibrateType.LIGHT:
                    if (Application.platform == RuntimePlatform.IPhonePlayer) {
                        //iOSHapticController.instance.TriggerImpactLight();

                    } else {

                    }
                    break;
                case Msg.Vibrate.VibrateType.MEDIUM:
                    if (Application.platform == RuntimePlatform.IPhonePlayer) {
                        //iOSHapticController.instance.TriggerImpactMedium();
                    } else {
                        Handheld.Vibrate();
                    }
                    break;
                case Msg.Vibrate.VibrateType.SUCCESS:
                    if (Application.platform == RuntimePlatform.IPhonePlayer) {
                        //iOSHapticController.instance.TriggerNotificationSuccess();
                    } else {                    
                    }
                    break;
                case Msg.Vibrate.VibrateType.WARNING:
                    if (Application.platform == RuntimePlatform.IPhonePlayer) {
                        //iOSHapticController.instance.TriggerNotificationWarning();
                    } else {
                        Handheld.Vibrate();
                    }
                    break;
            }
#endif
    }
}
