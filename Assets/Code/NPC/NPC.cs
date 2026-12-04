using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class NPC : Character
{
    [SerializeField] private float _negativeWeight = -2;
    [SerializeField] private float _positiveWeight = 1;
    private Iinteractable _currentInteractable;
    
    
    protected override void TickAI(float deltaTime)
    {
        if(LateTimer())
        {
            Vector3 vector5 = GetDirection();
            if(vector5.x < 0)
            {
                vector5.x = -1;
            }
            else if(vector5.x > 0)
            {
                vector5.x = 1;
            }
            _MoveDirection = vector5;
            SetSpeed(_moveSpeed);
        }

        FindInteractable();
    }

     protected override void TickPhysics(float fixeddeltaTime)
    {
        if(Timer())
        {
            Vector2 Move = new Vector2(_MoveDirection.x, _MoveDirection.y);
            _mover.Move(Move);
        }
      
    }

    protected override Vector3 GetDirection()
    {
        float x = Random.Range(_negativeWeight, _positiveWeight);

        return new Vector3(x,0,0);
    }

    protected override void TickAnim(float deltaTime)
    {
        _animator.UpdateAnim(_currentSpeed * _MoveDirection.x);
        if(_currentSpeed * _MoveDirection.x > 0)
        {
            _animator.SetDirection(true);
        }
        else if(_currentSpeed * _MoveDirection.x < 0)
        {
            _animator.SetDirection(false);
        }


    }

    

    private void FindInteractable()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 1f);
        foreach(Collider2D collider in colliders)
        {
            if(collider.TryGetComponent<Iinteractable>(out Iinteractable interactable))
            {
                _currentInteractable = interactable;
                break;
            }
            else
            {
                _currentInteractable = null;
            }
        }
    }

    private void Interact()
    {
        if(_currentInteractable != null)
        {
            _currentInteractable.Interact(gameObject);
        }
    }
}
