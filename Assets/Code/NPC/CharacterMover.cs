using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class CharacterMover : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb2D;
    [SerializeField] private float _moveSpeed = 3f;

    public void Move(Vector2 direction)
    {
        _rb2D.linearVelocity = direction * _moveSpeed;
    }
}
