using UnityEngine;

namespace BlastPuzzle.Client
{
    /// <summary>
    /// One tap per frame from mouse or touch. Works whichever input backend the project enables
    /// (Player Settings > Active Input Handling), so the scripts compile in a fresh project.
    /// </summary>
    public static class PointerInput
    {
        public static bool TryGetTap(out Vector2 screen)
        {
#if ENABLE_INPUT_SYSTEM
            var pointer = UnityEngine.InputSystem.Pointer.current;
            if (pointer != null && pointer.press.wasPressedThisFrame)
            {
                screen = pointer.position.ReadValue();
                return true;
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetMouseButtonDown(0))
            {
                screen = Input.mousePosition;
                return true;
            }
#endif
            screen = default;
            return false;
        }
    }
}
