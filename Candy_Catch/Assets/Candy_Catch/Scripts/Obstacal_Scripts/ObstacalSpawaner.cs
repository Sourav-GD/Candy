using UnityEngine;

public class ObstacalSpawaner : MonoBehaviour
{
    //public GameObject enamyPrefabs;
    public Transform[] spawnerPoint;
    public GameObject[] CandyPrefabs;
    public float speed = 10f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(SpawnObstacals), 0f, 1f);
    }

    public void SpawnObstacals()
    {
        int candy = Random.Range(0, CandyPrefabs.Length);
        int spawner= Random.Range(0, spawnerPoint.Length);

        Instantiate(CandyPrefabs[candy],spawnerPoint[spawner].position,Quaternion.identity);
    }
}

