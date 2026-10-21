using UnityEngine;

public class PlayerCameraCont : MonoBehaviour
{
    [SerializeField] private Transform _cameraPivot;
    [SerializeField] private float _rotationSpeed=5f;
    [SerializeField] private float _maxCameraYaw=60f;
    [SerializeField] private float _maxPitch=90f;
    [SerializeField] private float _returnSpeed=3f;

    private float _rotationX;
    private float _rotationY;
    private float _currentRotationX;
    private float _currentRotationY;

    private void Start()
    {
        Vector3 angle = _cameraPivot.localEulerAngles;
        _rotationX = angle.x;
        _rotationY= angle.y;
    }
    public void RotateCamera(Vector2 input)
    {
        Debug.Log(input);
        float mouseX = input.y*_rotationSpeed;
        float mouseY = input.x * _rotationSpeed;
        _currentRotationX = _cameraPivot.rotation.x+mouseX;

        _currentRotationY = _cameraPivot.rotation.y+mouseY;

        Debug.Log($"rotation {_currentRotationX}");
        _currentRotationX = Mathf.Clamp(_currentRotationX, -_maxCameraYaw, _maxCameraYaw);
        _currentRotationY = Mathf.Clamp(_currentRotationY, -_maxPitch, _maxPitch);

        _cameraPivot.localRotation = Quaternion.Euler(_currentRotationX, _currentRotationY, 0);
    }
    
}

