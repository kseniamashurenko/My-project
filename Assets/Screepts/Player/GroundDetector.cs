using UnityEngine;

public class GroundDetector : MonoBehaviour
{
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _checkDistance=0.1f;
    [SerializeField] private Transform _groundCheckTransform;

    public bool IsGrounded()
    {
        return Physics.OverlapSphere(_groundCheckTransform.position,  _checkDistance, _groundLayer).Length>0;
    }
}
