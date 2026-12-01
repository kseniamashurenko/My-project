//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class NPCmover : MonoBehaviour
{
    private Transform _target;
    private float _speed;
    private Vector3 _startPosition;
    private Vector3 _targetPosition;
    [SerializeField] private float _patrolRadius;
    [SerializeField] private NavMeshAgent _agent;

    public void MoveTo()
    {
        if(_target != null&&  _agent != null)
        {
            _agent.SetDestination(_targetPosition);
            _agent.speed= _speed;
        }
        else
        {
            _targetPosition= _startPosition;
            _agent.SetDestination(_targetPosition);
        }
    }

    public void GetDestinationPoint( Transform cord)
    {
        _target = cord;
        if (_target == null) return;
        _targetPosition = _target.position;
    } 
    public void Initialize(float f)
    {
        _speed = f;
        _startPosition = transform.position;
    }

}
