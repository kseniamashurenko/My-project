using UnityEngine;

public class PlayerCameraCont : MonoBehaviour
{
    [SerializeField] private Transform _cameraPivot;
    [SerializeField] private float _rotationSpeed = 5f;
    [SerializeField] private float _maxCameraYaw = 60f;
    [SerializeField] private float _maxPitch = 90f;
    [SerializeField] private float _returnSpeed = 3f;
    [SerializeField] private float _returnDelay=500f;

    private float _rotationX;
    private float _rotationY;
    private float _lastActionTimer;
    private float _currentRotationX;
    private float _currentRotationY;

    private void Start()
    {
        Vector3 angle = _cameraPivot.localEulerAngles;
        _rotationX = angle.x > 180f ? angle.x - 360f : angle.x;
        _rotationY = angle.y > 180f ? angle.y - 360f : angle.y;
    }
    public void RotateCamera(Vector2 input)
    {
        if (input.sqrMagnitude < 0.1f) 
        {
        //    _rotationX = 0f;
        //    _rotationY = 0f;
            return;

        }
       
        _rotationX -= input.y * _rotationSpeed;
        _rotationY += input.x * _rotationSpeed;

        _rotationX = Mathf.Clamp(_rotationX, -_maxCameraYaw, _maxCameraYaw);
        _rotationY = Mathf.Clamp(_rotationY, -_maxPitch, _maxPitch);

      //  _cameraPivot.localRotation = Quaternion.Euler(_rotationX, _rotationY, 0);

        _lastActionTimer = Time.time;
    }
    private void LateUpdate()
    {
        _cameraPivot.localRotation = Quaternion.Euler(_rotationX, _rotationY, 0);
    }
    private void Update()
    {
        if (Time.time - _lastActionTimer < _returnDelay) return;
        
            _rotationX = Mathf.Lerp(_rotationX, 0, _returnSpeed*Time.deltaTime);
            _rotationY = Mathf.Lerp(_rotationY, 0, _returnSpeed*Time.deltaTime);
        
    }
}

    


