using UnityEngine;
public enum BigBossState
{
    Idle,
Attacking
}

public class BigBoss_ai : MonoBehaviour
{
    public Transform playerPostion;
    int hysteresis = 2;

    SpriteRenderer spriteRenderer;


    public int attackDistance;
    public BigBossState currentState = BigBossState.Idle;
   void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, playerPostion.position);

        switch (currentState)
        {
            case BigBossState.Idle:
                if (distanceToPlayer < attackDistance)
                {
                    currentState = BigBossState.Attacking;
                    spriteRenderer.color = Color.purple;
                }
                break;

            case BigBossState.Attacking:
                if (distanceToPlayer > attackDistance + hysteresis)
                {
                    currentState = BigBossState.Idle;
                    spriteRenderer.color = Color.white;
                }
                break;
        }
        
    }
}
