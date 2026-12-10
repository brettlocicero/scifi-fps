using UnityEngine;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public static partial class InputManager
{
    public static PlayerInputActions Actions = new PlayerInputActions();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        Actions?.Dispose();
        Actions = new PlayerInputActions();
        Actions.Enable();
    }
}