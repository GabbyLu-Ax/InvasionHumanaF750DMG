using UnityEngine;
using UnityEngine.Rendering;

public class DisparoEnemin : MonoBehaviour
{
    [SerializeField] private Transform spawnPosition;
    [SerializeField] private GameObject prefab;

    [SerializeField] private float timeInvoke;
    private float time = 0f;
    private bool disparar = true;

    private void Start()
    {
        Invoke("CreateProjectile", 0f);

    }

    private void Update()
    {
        if (!disparar)
        {
            return;
        }

        time += Time.deltaTime;

        if (time >= timeInvoke)
        {
            CreateProjectile();
            time = 0f;
        }

    }

    public void CreateProjectile()
    {

        //Crear un objeto
        Instantiate(prefab, spawnPosition.position, Quaternion.identity);
    }

}

