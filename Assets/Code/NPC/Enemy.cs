using UnityEngine;

public class Enemy : Character
{
    [SerializeField] private float _detectionRange = 10f;

    private Transform _target;

    protected override void TickAI(float deltaTime)
    {
        
    }

    protected override void TickPhysics(float fixedDeltaTime)
    {
        
    }

    protected override void TickAnim(float deltaTime)
    {
        _animator.UpdateAnim(_currentSpeed);
    }       

    protected override Vector3 GetDirection()
    {
        if (_target == null)
            return Vector3.zero;

        Vector3 direction = _target.position - transform.position;
        direction.y = 0f;

        return direction;
    }

    
}
