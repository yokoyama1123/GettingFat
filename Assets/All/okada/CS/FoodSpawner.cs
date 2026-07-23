using UnityEngine;
using GettingFat.Food;

public class FoodSpawner : MonoBehaviour
{
    [Header("データ")]
    [SerializeField] private FoodDatabase foodDatabase;

    [Header("スポーン地点（Transform）")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("スポーン間隔（秒）")]
    [SerializeField] private float spawnInterval = 1.5f;

    [Header("同時に存在できる最大数（0なら無制限）")]
    [SerializeField] private int maxAlive = 10;

    [Header("スポーン設定")]
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private bool avoidSamePointTwice = true;

    [Header("床に底面を合わせる設定")]
    [SerializeField] private bool snapBottomToGround = true;
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundOffset = 0.01f;  // めり込み防止

    [Header("スコア表示（Prefab）")]
    [SerializeField] private ScorePopup scorePopupPrefab;

    private float timer = 0f;
    private int aliveCount = 0;
    private int lastPointIndex = -1;
    private bool isStopped = false;

    void Start()
    {
        timer = spawnInterval;

        if (spawnOnStart)
        {
            SpawnOne();
            timer = 0f;
        }
    }

    void Update()
    {
        if (isStopped) return;
        if (foodDatabase == null) return;
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        if (maxAlive > 0 && aliveCount >= maxAlive) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnOne();
        }
    }

    private void SpawnOne()
    {
        FoodData food = foodDatabase.GetRandom();
        if (food == null || food.prefab == null)
        {
            Debug.LogWarning("FoodData または Prefab が無効です");
            return;
        }

        int pointIndex = GetRandomSpawnPointIndex();
        Transform point = spawnPoints[pointIndex];

        GameObject obj = Instantiate(food.prefab, point.position, point.rotation);

        obj.transform.localScale = Vector3.Scale(obj.transform.localScale, food.prefabLocalScale);

        // 底面を床に合わせる
        if (snapBottomToGround)
        {
            SnapBottomToGround(obj);
        }

        // 湧いた瞬間にラベル表示
        var pickup = obj.GetComponent<FoodPickup>();
        if (pickup != null)
        {
            pickup.SetPopupPrefab(scorePopupPrefab);
            pickup.ShowLabelOnSpawn();
        }

        // 生存数カウント
        aliveCount++;
        var tracker = obj.AddComponent<SpawnedTracker>();
        tracker.Init(this);

        Debug.Log($"Spawned: {food.displayName} at {point.name}");
    }

    private void SnapBottomToGround(GameObject obj)
    {
        Renderer r = obj.GetComponentInChildren<Renderer>();
        if (r == null) return;

        Bounds b = r.bounds;
        float bottomY = b.min.y;

        Vector3 rayOrigin = new Vector3(b.center.x, b.max.y + 1f, b.center.z);

        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 20f, groundMask))
        {
            float groundY = hit.point.y;
            float delta = (groundY + groundOffset) - bottomY;

            obj.transform.position += new Vector3(0f, delta, 0f);
        }
    }

    private int GetRandomSpawnPointIndex()
    {
        if (!avoidSamePointTwice || spawnPoints.Length <= 1)
        {
            int idx = Random.Range(0, spawnPoints.Length);
            lastPointIndex = idx;
            return idx;
        }

        int index = lastPointIndex;
        int safety = 0;
        while (index == lastPointIndex && safety < 20)
        {
            index = Random.Range(0, spawnPoints.Length);
            safety++;
        }
        lastPointIndex = index;
        return index;
    }

    public void NotifyDestroyed()
    {
        aliveCount--;
        if (aliveCount < 0) aliveCount = 0;
    }

    private class SpawnedTracker : MonoBehaviour
    {
        private FoodSpawner owner;

        public void Init(FoodSpawner spawner)
        {
            owner = spawner;
        }

        private void OnDestroy()
        {
            if (owner != null)
            {
                owner.NotifyDestroyed();
            }
        }
    }

    public void StopSpawning()
    {
        isStopped = true;
    }
}
