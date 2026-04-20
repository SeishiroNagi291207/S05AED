using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float step = 1.5f; 

    public void MoveTowardsPlayer(Transform player)
    {
        Vector3 dir = (player.position - transform.position).normalized;
        transform.position += dir * step;
    }
}