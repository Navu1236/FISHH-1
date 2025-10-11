using System.Drawing;
using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    public GameObject prefab;
    public Transform[] spawnPoints;
    private GameObject[] currentFishes;
    void Start()
    {
        currentFishes = new GameObject[spawnPoints.Length];
        Spawn();
    }

    void Update()
    {
        CheckAndRespawn();
    }
    void Spawn()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            currentFishes[i] = Instantiate(prefab, spawnPoints[i].position, spawnPoints[i].rotation);
        }
    }
    void CheckAndRespawn()
    {
        for (int i = 0; i < currentFishes.Length; i++)
        {
            if (currentFishes[i] == null)
            {
                currentFishes[i] = Instantiate(prefab, spawnPoints[i].position, spawnPoints[i].rotation);
            }
        }
    }
}
