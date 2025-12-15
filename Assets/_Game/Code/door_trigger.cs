using UnityEngine;

public class door_trigger : MonoBehaviour
{
    public doorscript door;

    void Start()
    {

    }
    void Update()
    {

    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            door.openDoor();
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            door.DoorCloses();
        }
    }
}