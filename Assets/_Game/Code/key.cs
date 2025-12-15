using System;
using UnityEngine;
using UnityEngine.Events;

public class key : MonoBehaviour
{
    [SerializeField]
    private string _colliderScript;
    [SerializeField]
    private UnityEvent _collisionEntered;
    [SerializeField]
    private UnityEvent _collisionExit;

private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent(_colliderScript))
        {
            _collisionEntered.Invoke();
        }
    }

    private void OnCollisionExi2D(Collision2D col)
    {
        if (col.gameObject.GetComponent(_colliderScript))
        {
            _collisionExit?.Invoke();
        }
    }
}