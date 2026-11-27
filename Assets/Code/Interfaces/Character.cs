using Unity.VisualScripting;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    [SerializeField] protected float _moveSpeed = 3f;
    [SerializeField] protected int _health = 100;
    [SerializeField] protected Rigidbody2D _rb2D;
    [SerializeField] protected float _time = 1f;
    protected float _timer = 0f;

    protected void Move(Vector2 direction)
    {
        _rb2D.linearVelocity = direction * _moveSpeed;
    }

    protected abstract void TickAI(float deltaTime);
    

    protected abstract void TickPhysics(float fixeddeltaTime);
    

    private void Update()
    {
       TickAI(Time.deltaTime); 
    }

    private void FixedUpdate()
    {
       TickPhysics(Time.fixedDeltaTime); 
    }

    private bool Timer()
    {
        _timer += Time.deltaTime;
        if(_timer >= _time)
        {
            _timer = 0f;
            return true;

        }
        return false;
    }

    protected int GetDirection()
    {
        return  1;
    }


}
