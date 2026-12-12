using UnityEngine;

public class DespawnAfterTime : MonoBehaviour
{
    public float lifeTime = 7f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}