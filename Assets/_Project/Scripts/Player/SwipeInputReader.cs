using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Kornaaa.Player
{
    public enum SwipeDirection
    {
        Left,
        Right,
        Up,
        Down
    }

    /// <summary>
    /// Unity 6 New Input System ile mobil dokunmatik kaydırma, çift dokunma (Özel Yetenek),
    /// fare sürükleme ve klavye girişlerini okur. UI tıklamalarını yoksayar.
    /// </summary>
    public sealed class SwipeInputReader : MonoBehaviour
    {
        [Header("Kaydırma ve Çift Dokunma Hassasiyeti")]
        [SerializeField] private float minSwipeScreenPercent = 0.055f;
        [SerializeField] private float doubleTapMaxInterval = 0.32f;
        [SerializeField] private bool allowEditorMouseSwipe = true;
        [SerializeField] private bool allowKeyboard = true;

        public event Action<SwipeDirection> OnSwipe;
        public event Action OnTap;
        public event Action OnDoubleTap;
        public event Action OnRestartRequested;

        private bool _isTrackingPointer;
        private bool _swipeTriggered;
        private Vector2 _startScreenPos;
        private float _lastTapTime = -10f;

        private float MinSwipeDistancePixels => Mathf.Max(28f, Screen.width * minSwipeScreenPercent);

        private void OnEnable() => EnhancedTouchSupport.Enable();
        private void OnDisable() => EnhancedTouchSupport.Disable();

        private void Update()
        {
            bool handledTouch = ReadTouchInput();

            if (!handledTouch && allowEditorMouseSwipe)
            {
                ReadMouseSwipeInput();
            }

            if (allowKeyboard)
            {
                ReadKeyboardInput();
            }
        }

        private bool ReadTouchInput()
        {
            var activeTouches = Touch.activeTouches;
            if (activeTouches.Count == 0) return false;

            Touch primaryTouch = activeTouches[0];
            switch (primaryTouch.phase)
            {
                case TouchPhase.Began:
                    if (!IsPointerOverUi(primaryTouch.touchId))
                    {
                        BeginTracking(primaryTouch.screenPosition);
                    }
                    break;

                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    EvaluateDrag(primaryTouch.screenPosition);
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    EndTracking();
                    break;
            }

            return true;
        }

        private void ReadMouseSwipeInput()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            Vector2 pos = mouse.position.ReadValue();

            if (mouse.leftButton.wasPressedThisFrame)
            {
                if (!IsPointerOverUi(-1))
                {
                    BeginTracking(pos);
                }
            }
            else if (mouse.leftButton.isPressed)
            {
                EvaluateDrag(pos);
            }
            else if (mouse.leftButton.wasReleasedThisFrame)
            {
                EndTracking();
            }
        }

        private void ReadKeyboardInput()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame)
                OnSwipe?.Invoke(SwipeDirection.Left);
            else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame)
                OnSwipe?.Invoke(SwipeDirection.Right);
            else if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame)
                OnSwipe?.Invoke(SwipeDirection.Up);
            else if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame)
                OnSwipe?.Invoke(SwipeDirection.Down);

            if (kb.eKey.wasPressedThisFrame || kb.leftShiftKey.wasPressedThisFrame)
                OnDoubleTap?.Invoke();

            if (kb.rKey.wasPressedThisFrame)
                OnRestartRequested?.Invoke();
        }

        private void BeginTracking(Vector2 screenPosition)
        {
            _isTrackingPointer = true;
            _swipeTriggered = false;
            _startScreenPos = screenPosition;
        }

        private void EvaluateDrag(Vector2 currentScreenPosition)
        {
            if (!_isTrackingPointer || _swipeTriggered) return;

            Vector2 delta = currentScreenPosition - _startScreenPos;
            float threshold = MinSwipeDistancePixels;
            if (delta.sqrMagnitude < threshold * threshold) return;

            _swipeTriggered = true;

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                OnSwipe?.Invoke(delta.x > 0f ? SwipeDirection.Right : SwipeDirection.Left);
            else
                OnSwipe?.Invoke(delta.y > 0f ? SwipeDirection.Up : SwipeDirection.Down);
        }

        private void EndTracking()
        {
            if (_isTrackingPointer && !_swipeTriggered)
            {
                float now = Time.unscaledTime;
                if (now - _lastTapTime <= doubleTapMaxInterval)
                {
                    _lastTapTime = -10f;
                    OnDoubleTap?.Invoke();
                }
                else
                {
                    _lastTapTime = now;
                    OnTap?.Invoke();
                }
            }

            _isTrackingPointer = false;
            _swipeTriggered = false;
        }

        private static bool IsPointerOverUi(int pointerId)
        {
            if (EventSystem.current == null) return false;
            return pointerId >= 0
                ? EventSystem.current.IsPointerOverGameObject(pointerId)
                : EventSystem.current.IsPointerOverGameObject();
        }
    }
}
