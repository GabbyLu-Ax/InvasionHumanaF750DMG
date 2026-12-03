using UnityEngine;

public class PatrullajeIsecto : MonoBehaviour
{
    [SerializeField] private ProjectilesControllers projectiles;

    public SpriteRenderer spriteRender;

    [SerializeField] private float speed;

    private float waitTime;

    public Transform[] movesSpots;

    public float startWaitTime = 2f;

    private int i = 0;

    private bool hasShot;

    private void Awake()
    {

        spriteRender = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        waitTime = startWaitTime;
    }

    private void Update()
    {
        Vector2 target = movesSpots[i].position;
        bool arrived = Vector2.Distance(transform.position, target) < 0.1f;

        if (!arrived)
        {

            spriteRender.flipX = target.x < transform.position.x;

        }

        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (arrived)
        {


            if (!hasShot)
            {
                hasShot = true;


            }

            if (waitTime <= 0)
            {
                if (movesSpots[i] != movesSpots[movesSpots.Length - 1])
                {
                    i++;
                }
                else
                {
                    i = 0;
                }

                waitTime = startWaitTime;
                hasShot = false;
            }
            else
            {
                waitTime -= Time.deltaTime;
            }
        }
    }
}
