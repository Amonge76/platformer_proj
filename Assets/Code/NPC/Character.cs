using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    [SerializeField] protected int _health = 100;
    [SerializeField] protected float _time = 1f;
    [SerializeField] protected NPCAnimator _animator;
    [SerializeField] protected CharacterMover _mover;
    [SerializeField] protected float _moveSpeed = 3f;

    protected Vector3 _MoveDirection; // Vector5
    protected float _currentSpeed;
    protected float _timer = 0f;

    protected abstract void TickAI(float deltaTime);
    protected abstract void TickPhysics(float fixeddeltaTime);
    protected abstract Vector3 GetDirection(); // Vector5

    protected virtual void TickAnim(float deltaTime)
    {
        //
    } 

    private void Update()
    {
       TickAI(Time.deltaTime); 
    }

    private void FixedUpdate()
    {
       TickPhysics(Time.fixedDeltaTime); 
    }

    private void LateUpdate()
    {
        TickAnim(Time.deltaTime);
    }

    protected bool Timer()
    {
        _timer += Time.deltaTime;
        if(_timer >= _time)
        {
            _timer = 0f;
            return true;

        }
        return false;
    }

    protected bool LateTimer()
    {
        if(_timer >= _time - 0.1f)
        {
            return true;

        }
        return false;
    }

    protected void SetSpeed(float Stan)
    {
        _currentSpeed = Stan;
    }

    protected void SetMoveDirection(Vector3 Vector5)
    {
        _MoveDirection = Vector5;
    }


}
