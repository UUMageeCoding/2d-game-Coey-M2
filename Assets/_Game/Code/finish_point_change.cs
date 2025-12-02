using UnityEngine;

public class finish_point_change : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Scene_controller.instance.NextLevel();
        }
    }
}