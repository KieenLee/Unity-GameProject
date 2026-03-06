using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestAttackenemy : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            Debug.Log("Collided with Enemy: " + collision.name);
            collision.GetComponent<EnemyBase>()?.TakeDamage(10);
        }
    }
}
