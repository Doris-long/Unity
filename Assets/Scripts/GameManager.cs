using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Prefabs & References")]
    public GameObject sharkPrefab;
    public GameObject goldPrefab;
    public GameObject oxygenPrefab;
    public PlayerController player;
    public Transform backgroundTransform;

    [Header("Map Bounds (Khớp Background)")]
    public float mapHalfWidth = 21.38f;
    public float mapHalfHeight = 10.07f;

    [Header("Spawn Timers & Limits")]
    public float sharkSpawnInterval = 2.5f;
    public float goldSpawnInterval = 3.0f;
    public float oxygenSpawnInterval = 6.0f;
    public int oxygenPerSpawn = 2;

    [Header("Shark Count Scaling (Tối đa 6 con)")]
    public int baseSharkCount = 1;
    public int maxSharkCount = 6;
    public float sharkStaggerDelay = 0.25f;

    [Header("Difficulty Speed Scaling")]
    public float baseSharkSpeed = 4f;
    public float speedIncrease = 1.5f;
    public int scoreMilestone = 45;
    public float maxSharkSpeed = 14f;

    void Awake()
    {
        SyncBoundsFromBackground();
    }

    void Start()
    {
        SyncBoundsFromBackground();

        if (player == null)
            player = FindFirstObjectByType<PlayerController>();

        if (player != null)
            player.SetMapBounds(mapHalfWidth, mapHalfHeight);

        InvokeRepeating(nameof(SpawnSharkWave), 1f, sharkSpawnInterval);
        InvokeRepeating(nameof(SpawnGold), 1f, goldSpawnInterval);
        InvokeRepeating(nameof(SpawnOxygenBatch), 2f, oxygenSpawnInterval);
    }

    public void SyncBoundsFromBackground()
    {
        if (backgroundTransform == null)
        {
            GameObject bg = GameObject.Find("Background");
            if (bg != null)
                backgroundTransform = bg.transform;
        }

        if (backgroundTransform != null)
        {
            SpriteRenderer sr = backgroundTransform.GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                mapHalfWidth = sr.bounds.extents.x;
                mapHalfHeight = sr.bounds.extents.y;
            }
            else
            {
                mapHalfWidth = Mathf.Abs(backgroundTransform.localScale.x) * 0.5f;
                mapHalfHeight = Mathf.Abs(backgroundTransform.localScale.y) * 0.5f;
            }
        }
    }

    void SpawnSharkWave()
    {
        if (sharkPrefab == null) return;

        int currentLevel = 0;
        if (player != null && scoreMilestone > 0)
            currentLevel = player.score / scoreMilestone;

        int sharkCountThisWave = Mathf.Clamp(baseSharkCount + currentLevel, 1, maxSharkCount);
        float currentSharkSpeed = Mathf.Min(maxSharkSpeed, baseSharkSpeed + (currentLevel * speedIncrease));

        StartCoroutine(SpawnSharksRoutine(sharkCountThisWave, currentSharkSpeed));
    }

    IEnumerator SpawnSharksRoutine(int count, float speed)
    {
        float minY = -(mapHalfHeight - 0.8f);
        float maxY = mapHalfHeight - 0.8f;

        for (int i = 0; i < count; i++)
        {
            if (sharkPrefab == null) yield break;

            int dir = Random.value > 0.5f ? 1 : -1;
            float spawnX = dir == 1 ? -(mapHalfWidth + 1.5f) : (mapHalfWidth + 1.5f);

            // Chia đều làn theo chiều cao map để cá mập không đè lên nhau
            float spawnY;
            if (count == 1)
            {
                spawnY = Random.Range(minY, maxY);
            }
            else
            {
                float t = (float)i / (count - 1);
                float laneY = Mathf.Lerp(minY, maxY, t);
                spawnY = Mathf.Clamp(laneY + Random.Range(-0.4f, 0.4f), minY, maxY);
            }

            GameObject shark = Instantiate(sharkPrefab, new Vector3(spawnX, spawnY, 0f), Quaternion.identity);
            SharkMovement movement = shark.GetComponent<SharkMovement>();
            if (movement != null)
                movement.Initialize(dir, speed, mapHalfWidth + 3f);

            if (sharkStaggerDelay > 0f && i < count - 1)
                yield return new WaitForSeconds(sharkStaggerDelay);
        }
    }

    void SpawnGold()
    {
        if (goldPrefab == null) return;
        Instantiate(goldPrefab, GetRandomMapPosition(), Quaternion.identity);
    }

    void SpawnOxygenBatch()
    {
        if (oxygenPrefab == null) return;

        for (int i = 0; i < oxygenPerSpawn; i++)
        {
            Instantiate(oxygenPrefab, GetRandomMapPosition(), Quaternion.identity);
        }
    }

    Vector3 GetRandomMapPosition()
    {
        float x = Random.Range(-(mapHalfWidth - 1f), mapHalfWidth - 1f);
        float y = Random.Range(-(mapHalfHeight - 0.8f), mapHalfHeight - 0.8f);
        return new Vector3(x, y, 0f);
    }
}