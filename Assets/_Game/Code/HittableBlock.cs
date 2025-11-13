using System.Runtime.CompilerServices;
using UnityEngine;

public class HittableBlock : MonoBehaviour
{
    private event System.Action _hit;

    private void OnCollisionEnter2D(Collision2D other)
    {
        var player = other.gameObject.GetComponent<PlayerController_TopDown>();
        if (player && other.contacts[0].normal.y > 0)
        {
            _hit?.Invoke();
        }
    }
}