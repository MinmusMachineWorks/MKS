using UnityEngine;

namespace WOLF
{
    /// <summary>
    /// Holds an input lock while the pointer is over a uGUI window, so hovers and clicks on the
    /// window don't also reach what's behind it. At the Space Center, buildings highlight and open
    /// on Unity's OnMouseOver and OnMouseDown, which check only the KSC_FACILITIES lock, not uGUI's
    /// raycasts. In flight and the Tracking Station, the click on a vessel's own orbit (the
    /// add-maneuver menu) checks only the MAP_UI lock. Call <see cref="Update"/> from the owner's
    /// Update and <see cref="Release"/> when the owner goes.
    /// </summary>
    public sealed class WindowClickBlock
    {
        private const ControlTypes Locks = ControlTypes.KSC_FACILITIES | ControlTypes.MAP_UI;
        private readonly string _id;
        private bool _held;

        public WindowClickBlock(string id)
        {
            _id = id;
        }

        public void Update(RectTransform window)
        {
            var over = window != null && window.gameObject.activeInHierarchy && Contains(window);
            if (over == _held)
            {
                return;
            }
            // A click that just closed the window is still this frame's: keep the lock through the
            // frame of the button's release.
            if (!over && (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1)))
            {
                return;
            }
            if (over)
            {
                InputLockManager.SetControlLock(Locks, _id);
            }
            else
            {
                InputLockManager.RemoveControlLock(_id);
            }
            _held = over;
        }

        public void Release()
        {
            if (_held)
            {
                InputLockManager.RemoveControlLock(_id);
            }
            _held = false;
        }

        private static bool Contains(RectTransform window)
        {
            var canvas = window.GetComponentInParent<Canvas>();
            canvas = canvas == null ? null : canvas.rootCanvas;
            var camera = canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera;
            return RectTransformUtility.RectangleContainsScreenPoint(window, Input.mousePosition, camera);
        }
    }
}
