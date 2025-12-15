using UnityEngine;
using System.Collections;

public class doorscript : MonoBehaviour
{
    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // You can add per-frame logic here if needed
    }

    public void openDoor()
    {
        anim.SetBool("Opens", true);
    }
    public void DoorCloses()
    {
        anim.SetBool("Opens", false);
    }
    void CollEnable()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = true;
        }
        col.enabled = false;
    }
}
