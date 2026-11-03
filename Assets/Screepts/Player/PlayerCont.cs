using UnityEngine;

public class PlayerCont : MonoBehaviour
{
    private EventBus eventBus;
    private bool _isDead;
    private bool _isGrounded;
    [SerializeField] private PlayerAnim _playerAnim;
    [SerializeField] private PlayerMoveCont _playerMove;
    [SerializeField] private PlayerCameraCont _playerCamCont;
    [SerializeField] private PlayerShootCont _playerShoot;
    [SerializeField] private GroundDetector _groundDetector;
    private void OnEnable()
    {
        eventBus = GameManager.Instance.eventBus;
        _playerMove.Initialize(_playerAnim);
        eventBus.OnMovePressed += OnMove;
        eventBus.OnLeftMouseButtonPressed += OnLeftMouseButton;
        eventBus.OnFPressed += OnF;
        eventBus.OnSpacePressed += OnSpace;
        eventBus.OnShiftPressed += OnShift;
        eventBus.OnLookPressed += OnLook; 

    }
    private void OnDisable()
    {
        eventBus.OnMovePressed -= OnMove;
        eventBus.OnLeftMouseButtonPressed -= OnLeftMouseButton;
        eventBus.OnFPressed -= OnF;
        eventBus.OnSpacePressed -= OnSpace;
        eventBus.OnShiftPressed -= OnShift;
        eventBus.OnLookPressed -= OnLook;
    }

    private void OnMove(Vector2 move)
    {
        if (_isDead) return;
        _playerMove.GetMoveInput(move);
        //Vector3 moveVector = new Vector3(move.x, 0f, move.y);
        //transform.Translate(moveVector * Time.deltaTime, Space.World);
    }  
    private void OnF()
    {
        if (_isDead) return;
        Debug.Log("On F");
    }
    private void OnSpace()
    {
        if (_isDead) return;
        Debug.Log("jump");
        _playerMove.GetSpaceInput();
    }
    private void OnLook(Vector2 look)
    {
        if (_isDead) return;
        _playerCamCont.RotateCamera(look);
        _playerMove.GetLookInfo(look);
    }
    private void OnShift(bool isPressed)
    {
        if (_isDead) return;
        Debug.Log(isPressed);
        _playerMove.GetShiftInfo(isPressed);
    }
    private void OnLeftMouseButton()
    {
        if (_isDead) return;
        Debug.Log("LeftButton");
    }
    private void FixedUpdate()
    {
        if (_isDead) return;
        NotifyGrounded();
    }
    private void NotifyGrounded()
    {
        if (_isDead) return;
        bool isGrounded = _groundDetector.IsGrounded();
        _playerMove.GetGroundedInfo(isGrounded);
    }
}
