using UnityEngine;

public class TriggerWolf : MonoBehaviour
{
    Animator _animator;
    GameObject _player;

    void Start()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _animator = GetComponent<Animator>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == _player)
            _animator.SetBool("isNearPlayer", true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == _player)
            _animator.SetBool("isNearPlayer", false);
    }
}
