using UnityEngine;
 
public class EnemyDamage : MonoBehaviour
{
    public int damage = 1;
 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // ¿Ha chocado con el jugador?
        Movimiento2D player = collision.gameObject.GetComponent<Movimiento2D>();
 
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}