using Clickbait.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;

public class DuckingDetection : MonoBehaviour
{
    [SerializeField] Transform _vrCam;
    [SerializeField] Transform _cubeSpawnPointsParent;

    [SerializeField] float _duckThreshold = 0.5f;
    [SerializeField] float _cubeSpawnPointsGap = 0.2f;

    CapsuleCollider _capsuleCollider;
    
    Vector3 _initialHeadsetPosition;
    bool _headsetPositionMarked;
    [SerializeField, NonEditable] bool _isDucking;

    void Start()
    {
        _capsuleCollider = _vrCam.GetComponent<CapsuleCollider>();

        Invoke(nameof(MarkDefaultHeadsetPosition), 2);
    }

    // Incase the user doesn't manually mark their height
    void MarkDefaultHeadsetPosition()
    {
        if (!_headsetPositionMarked)
        {
            MarkHeadsetHeight();
        }
    }


    public void MarkHeadsetPosition(InputAction.CallbackContext context)
    {
        if ((context.phase == InputActionPhase.Started || context.phase == InputActionPhase.Performed))
        {
            MarkHeadsetHeight();
        }
    }

    void MarkHeadsetHeight()
    {
        print("Headset height marked");
        _initialHeadsetPosition = _vrCam.position;
        _headsetPositionMarked = true;
        _cubeSpawnPointsParent.position = new Vector3(_cubeSpawnPointsParent.position.x,
            _initialHeadsetPosition.y - _cubeSpawnPointsGap,
            _cubeSpawnPointsParent.position.z);
    }

    void Update()
    {
        if (!_headsetPositionMarked) return;

        float currentHeadsetY = _vrCam.position.y;
        float duckDistance = _initialHeadsetPosition.y - currentHeadsetY;

        if (duckDistance >= _duckThreshold && !_isDucking)
        {
            Duck();
            _isDucking = true;
        }
        else if (duckDistance < _duckThreshold && _isDucking)
        {
            UnDuck();
            _isDucking = false;
        }
    }

    void Duck()
    {
        _capsuleCollider.enabled = false;
    }

    void UnDuck()
    {
        _capsuleCollider.enabled = true;
    }
}