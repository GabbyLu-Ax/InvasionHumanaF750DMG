using UnityEngine;

public class CompleteInjections : MonoBehaviour
{
    public static CompleteInjections Instance;

    [SerializeField] private int fruits;
    private int playerInjectionsCollections = 0;

    public bool _completeInjections = false;

    private void Awake()
    {
        Instance = this;
    }
    public void CollectInjections()
    {
        playerInjectionsCollections++;

        if (playerInjectionsCollections == fruits)
        {
            _completeInjections = true;
        }
    }
}
