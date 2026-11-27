using UnityEngine;

public class Enemy : Character
{
    private Iinteractable _currentInteractable;
    
    protected override void TickAI(float deltaTime)
    {
        
    }

     protected override void TickPhysics(float fixeddeltaTime)
    {
        //Move(new Vector2(1, 0));
    }

    private void FindInteractable()
    {
        
    }
}

