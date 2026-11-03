using UnityEngine;

public class PlayerMoveCont : MonoBehaviour
{
    private Vector2 _moveInput;
    private bool _shiftInput;
   private bool _isGrounded;
   private bool _isSpacePressed;
    private float _lookInput;
    private float _newRotation = 0f;

    [SerializeField] private float _jumpForce;

    private PlayerAnim _playerAnim;
    [Header("Move Input")]
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _walkingSpeed;
    [SerializeField] private float _runningSpeed;
    [SerializeField] private float _rotationSpeed;
    private float _currentSpeed;

    #region GetInput
    public void GetMoveInput(Vector2 input)
    {
        _moveInput= input;
    }
    public void Initialize(PlayerAnim a)
    {
        _playerAnim = a;
    }
    public void GetShiftInput(bool isPresed)
    {
        _shiftInput= isPresed;
    }
    public void GetSpaceInput()
    {
        _isSpacePressed = true;
    }
    #endregion

    private void Move()
    {
        CalculateSpeed();
        Vector3 moveX= (_moveInput.x*transform.right+ _moveInput.y * transform.forward) *_currentSpeed * Time.fixedDeltaTime; 
       // float moveZ =_moveInput.y*transform.forward.z*_currentSpeed*Time.fixedDeltaTime;
        float moveY = _rb.linearVelocity.y;
        if (_isSpacePressed && _isGrounded)
        {
            moveY = _jumpForce;
            _isSpacePressed = false;
        }
        Vector3 linearVelocity = new Vector3(0, moveY, 0)+moveX;
        _rb.linearVelocity= linearVelocity;
    }
    public void GetShiftInfo(bool g)
    {
        _shiftInput = g;
    }
    public void GetLookInfo(Vector2 input)
    {
        if (input.sqrMagnitude < 0.1f)
        {
            _lookInput= 0f;
            return;
        }
      
        _lookInput = input.x;
    }

    private void RotatePlayer()
    {
         _newRotation +=  _lookInput * _rotationSpeed * Time.deltaTime;
       // transform.Rotate(new Vector3(0f, newRotation,0f), Space.Self);
       transform.localRotation=Quaternion.Euler(0f, _newRotation, 0f);
    }
    private void CalculateSpeed()
    {
        bool isMoving = _moveInput.sqrMagnitude > 0.1f;
        if (isMoving && !_shiftInput)
        {
            _currentSpeed = _walkingSpeed;
        }
        else if (isMoving && _shiftInput)
        {
            _currentSpeed = _runningSpeed;
        }
        else
        {
            _currentSpeed = 0;
        }
    }

    private void Update()
    {
        Move();
        UpdateAnim();
        RotatePlayer();
    }
    private void UpdateAnim()
    {
        _playerAnim.RunningAnim(_currentSpeed, _moveInput);
    }
    public void GetGroundedInfo(bool t)
    {
       
        _isGrounded = t;
        if( !_isGrounded)
        {
            _isSpacePressed = false;
        } 
    }
    public void GetJumpInput()
    {
        if (!_isGrounded)
        {
            return;
        }
        _isSpacePressed = true;
    }
}
