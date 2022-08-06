

public class JBiOSNative {
    #if UNITY_IOS && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport( "__Internal" )]
	private static extern void _JBIOSNative_UpdateAudioSession();
    #endif

    public static void UpdateAudioSession() {
        #if UNITY_IOS && !UNITY_EDITOR
            _JBIOSNative_UpdateAudioSession();
        #endif
    }
}
