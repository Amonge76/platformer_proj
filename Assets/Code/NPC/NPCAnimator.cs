using System.Collections.Generic;
using UnityEngine;

public class NPCAnimator : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private List<SpriteRenderer> _NPCPart;

     private const string _move = "speed";

     public void UpdateAnim(float move)
    {
        if(_animator == null)
        {
            return;
        }
        _animator.SetFloat(_move, move);
    }

    public void SetState(float state)
    {
        //
    }

    public void SetDirection(bool isRight)
    {
        foreach(var part in _NPCPart)
        {
            part.flipX = !isRight;
        }
    }
}
