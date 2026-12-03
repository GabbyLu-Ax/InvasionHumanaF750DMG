using UnityEngine;

public class ProjectilesControllers : MonoBehaviour
{
    [SerializeField] private Transform spawnPosition;
    [SerializeField] private GameObject prefab;

    private void Start()
    {
        Invoke("CreateProjectile", 0f);

    }


    public void CreateProjectile()
    {

        Debug.Log("Disparo");
        Instantiate(prefab, spawnPosition.position, Quaternion.identity);
    }

}
