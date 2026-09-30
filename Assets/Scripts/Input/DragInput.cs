using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using InputTouchPhase = UnityEngine.InputSystem.TouchPhase;

public class DragInput : MonoBehaviour, IPlayerMovementInput
{
    private int activeTouchId = -1;
    private Vector2 previousTouchPosition;

    private float accumulatedHorizontalInputDelta;
    private float consumedHorizontalInputDelta;
    private float accumulatedVerticalInputDelta;
    private float consumedVerticalInputDelta;
    [SerializeField, Range(0f, 1f)] private float screenInputRatio = 0.4f;

    public float ConsumeHorizontalDelta(){
        consumedHorizontalInputDelta = accumulatedHorizontalInputDelta;
        accumulatedHorizontalInputDelta = 0f;
        return consumedHorizontalInputDelta;
    }

    private float CalculateHorizontalDelta(Vector2 activeTouchPosition){
        accumulatedHorizontalInputDelta += (activeTouchPosition.x- previousTouchPosition.x) / Screen.width;
        return accumulatedHorizontalInputDelta;

    }
    public float ConsumeVerticalDelta(){
        consumedVerticalInputDelta = accumulatedVerticalInputDelta;
        accumulatedVerticalInputDelta = 0f;
        return consumedVerticalInputDelta;
    }
    private float CalculateVerticalDelta(Vector2 activeTouchPosition){
        accumulatedVerticalInputDelta += (activeTouchPosition.y - previousTouchPosition.y) / Screen.height;
        return accumulatedVerticalInputDelta;
    }   

    private void ResetInput(){
        activeTouchId = -1;
        previousTouchPosition = Vector2.zero;
        accumulatedHorizontalInputDelta = 0;
        accumulatedVerticalInputDelta = 0f;

    }

    private void OnEnable(){
        ResetInput();
        EnhancedTouchSupport.Enable();
    }
    
    private void OnDisable(){
        EnhancedTouchSupport.Disable();
    }

    private void Update(){
    // Oyun oynanmıyorsa eski girişleri taşıma.
    if (GameManager.Instance == null ||
        GameManager.Instance.CurrentState != GameState.Playing)
    {
        ResetInput();
        return;
    }

    var touches = EnhancedTouch.activeTouches;

    // Henüz bir dokunmayı takip etmiyorsak yenisini seç.
    if (activeTouchId == -1)
    {
        foreach (var touch in touches)
        {
            if (touch.phase != InputTouchPhase.Began)
                continue;

            if (touch.screenPosition.y > Screen.height * screenInputRatio)
                continue;

            activeTouchId = touch.touchId;
            previousTouchPosition = touch.screenPosition;

            // İlk dokunmada hareket üretme.
            return;
        }

        return;
    }

    // Bir dokunmayı takip ediyorsak yalnızca onu işle.
    foreach (var touch in touches)
    {
        if (touch.touchId != activeTouchId)
            continue;

        if (touch.phase == InputTouchPhase.Canceled)
        {
            ResetInput();
            return;
        }

        if (touch.phase == InputTouchPhase.Ended)
        {
            // Parmağın bırakıldığı son konumu da hesaba kat.
            CalculateHorizontalDelta(touch.screenPosition);
            CalculateVerticalDelta(touch.screenPosition);
            previousTouchPosition = touch.screenPosition;

            activeTouchId = -1;
            previousTouchPosition = Vector2.zero;
            return;
        }

        if (touch.phase == InputTouchPhase.Moved)
        {
            CalculateHorizontalDelta(touch.screenPosition);
            CalculateVerticalDelta(touch.screenPosition);
            previousTouchPosition = touch.screenPosition;
        }

        return;
    }

    // Takip edilen dokunma listede artık bulunamıyorsa temizle.
    ResetInput();
    }
}
