using UnityEngine;

public class PlatformBlue : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private GameObject target0;
    [SerializeField] private GameObject target1;

    private GameObject currentObjective;

    private bool mover = false;

    private void Start()
    {
        currentObjective = target0;
    }

    private void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, currentObjective.transform.position, speed * Time.deltaTime);

        if (transform.position == currentObjective.transform.position)
        {
            if (currentObjective == target0)
            {
                currentObjective = target1;
            }
            else
            {
                currentObjective = target0;
            }
        }
    }
}
