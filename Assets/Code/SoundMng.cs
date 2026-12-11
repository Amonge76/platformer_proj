
using UnityEngine;

public class SoundMng : MonoBehaviour
{
    [SerializeField] private AudioSource _attackS;
    [SerializeField] private AudioSource _jumpS;


    private EventBus _eventBus;

    private void Awake()
    {
        _eventBus = GameManager.Instance.Inet;
    }

    private void OnEnable()
    {
        if (_eventBus == null)
            return;

        _eventBus._onJump += PlayJumpSound;
        _eventBus._onAttack += PlayAttackSound;
    }

    private void OnDisable()
    {
        if (_eventBus == null)
            return;

        _eventBus._onJump -= PlayJumpSound;
        _eventBus._onAttack -= PlayAttackSound;
    }

    private void PlayJumpSound()
    {
        if (_jumpS != null)
            _jumpS.Play();
    }

    private void PlayAttackSound()
    {
        if (_attackS != null)
            _attackS.Play();
}
}
