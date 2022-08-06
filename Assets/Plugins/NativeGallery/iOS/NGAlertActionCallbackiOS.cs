#if !UNITY_EDITOR && UNITY_IOS
using UnityEngine;

namespace NativeGalleryNamespace
{
    public class NGAlertActionCallbackiOS : MonoBehaviour {

		private static NGAlertActionCallbackiOS instance;

		private float nextBusyCheckTime;

        public static bool IsBusy { get; private set; }

		private NativeGallery.AlertDialogCallback callback;

		[System.Runtime.InteropServices.DllImport( "__Internal" )]
		private static extern int _NativeGallery_IsAlertActionPicked();

		[System.Runtime.InteropServices.DllImport( "__Internal" )]
		private static extern void _NativeGallery_DisplayAlertAction( string title, string message, string[] options, int count);

		public static void Initialize(NativeGallery.AlertDialogCallback callback, string title, string message, string[] options)
		{
			if( IsBusy )
				return;

			if( instance == null )
			{
				instance = new GameObject( "NGAlertActionCallbackiOS" ).AddComponent<NGAlertActionCallbackiOS>();
				DontDestroyOnLoad( instance.gameObject );
			}

			instance.callback = callback;

			instance.nextBusyCheckTime = Time.realtimeSinceStartup + 1f;
			IsBusy = true;

			_NativeGallery_DisplayAlertAction(title, message, options, options.Length);
		}

		protected void Update()
		{
			if(!IsBusy)
				return;
			
			if( Time.realtimeSinceStartup < nextBusyCheckTime )
				return;

			nextBusyCheckTime = Time.realtimeSinceStartup + 1f;

			// -1 means we are actively picking option
			var selectedOption = _NativeGallery_IsAlertActionPicked();
			if( selectedOption == -1 )
				return;
					
			IsBusy = false;

			var _callback = callback;
			callback = null;

			if( _callback != null )
				_callback( selectedOption );
		}
    }
}
#endif