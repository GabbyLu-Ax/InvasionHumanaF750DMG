using UnityEngine;

public class JumpDamage : MonoBehaviour
{
    public Collider2D colli;

    public Animator animator;

    public float jumpForce;

    public int lifes = 2;


    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Rigidbody2D>().linearVelocity = (Vector2.up * jumpForce);
            LosseLifeAndHit();
            CheckLife();
        }
    }

    public void LosseLifeAndHit()
    {
        lifes--;
        animator.Play("HitAnimationHuman1");
    }

    public void CheckLife()
    {
        if (lifes == 0)
        {
            Invoke("EnemyDie", 0.2f);

        }
    }

    public void EnemyDie()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        gameObject.transform.GetChild(0).gameObject.SetActive(true);
        Destroy(gameObject, 0.5f);
    }
}
