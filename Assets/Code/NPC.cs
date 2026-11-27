using UnityEngine;

public class NPC : Character
{
    private Iinteractable _currentInteractable;
    
    protected override void TickAI(float deltaTime)
    {
        FindInteractable();
    }

     protected override void TickPhysics(float fixeddeltaTime)
    {
       Move(new Vector2(1,0)); 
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
