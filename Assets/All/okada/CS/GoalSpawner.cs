using UnityEngine;

public class GoalSpawner : MonoBehaviour
{
    [Header("ゴールPrefab")]
    [SerializeField] private GameObject goalPrefab;

    [Header("出現位置")]
    [SerializeField] private Transform spawnPoint;

    [Header("FoodSpawner（止める用）")]
    [SerializeField] private FoodSpawner foodSpawner;

    [Header("出現までの時間（秒）")]
    [SerializeField] private float goalTime = 60f;

    private float timer = 0f;
    private bool spawned = false;

    void Update()
    {
        if (spawned) return;

        timer += Time.deltaTime;
        if (timer >= goalTime)
        {
            SpawnGoal();
            spawned = true;
        }
    }

    void SpawnGoal()
    {
        Vector3 pos = spawnPoint ? spawnPoint.position : transform.position;
        Quaternion rot = spawnPoint ? spawnPoint.rotation : Quaternion.identity;

        if (foodSpawner != null)
        {
            foodSpawner.StopSpawning();
        }

        Instantiate(goalPrefab, pos, rot);
        Debug.Log("Goal spawned!");
    }
}
