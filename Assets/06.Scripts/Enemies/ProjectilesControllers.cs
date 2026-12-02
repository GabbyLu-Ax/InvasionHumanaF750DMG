using UnityEngine;

public class ProjectilesControllers : MonoBehaviour
{
    [SerializeField] private Transform spawnPosition;
    [SerializeField] private GameObject prefab;


    public void CreateProjectile()
    {

        //Crear un objeto
        Instantiate(prefab, spawnPosition.position, Quaternion.identity);
    }

}
