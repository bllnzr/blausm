
/* Iståke Locations API */


using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using UnityEngine;

/**
 * Enables the use of await with Unity AsyncOperations
 * Adapted from https://gist.github.com/mattyellen/d63f1f557d08f7254345bff77bfdc8b3
 * Feel free to remove this class if you're already extending AsyncOperation.GetAwaiter elsewhere.
 */
public static class IstaakeLocationsExtensionMethods {
    public static TaskAwaiter GetAwaiter(this AsyncOperation asyncOp) {
        var tcs = new TaskCompletionSource<object>();
        asyncOp.completed += obj => { tcs.SetResult(null); };
        return ((Task)tcs.Task).GetAwaiter();
    }
}