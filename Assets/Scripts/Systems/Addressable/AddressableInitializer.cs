using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Systems.Addressable
{
    public static class AddressableInitializer
    {
        private static bool initialized;

        public static async UniTask EnsureInitializedAsync()
        {
            if (initialized) return;
            await Addressables.InitializeAsync().ToUniTask();
            initialized = true;
            Debug.Log("Addressables Initialized");
        }
    }
}