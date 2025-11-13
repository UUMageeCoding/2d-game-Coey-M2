using System.Transactions;
using Unity.VisualScripting;
using UnityEngine;

public class weeEnemy : MonoBehaviour
{
    public Transform playerPostion;

    Vector2 directionToPlayer;
    int EnemSpeed = 3;

    public float EnemySpeed { get; private set; }

    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        if (playerPostion != null)
        {
            directionToPlayer = (playerPostion.position - transform.position).normalized;
            
        }
        if (playerPostion.position - transform.position != Vector3.zero) MoveToPlayer(EnemySpeed);
    }
    public void MoveToPlayer(float speed)
    {
        transform.position = Vector2.MoveTowards(transform.position, playerPostion.position, speed * Time.deltaTime);
    }
}
