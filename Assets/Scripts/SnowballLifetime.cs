using UnityEngine;

public class SnowballLifetime : MonoBehaviour
{
    public float maxDistance = 5f;
    public float maxLifetime = 8f;

    private Vector3 _spawnPosition;

    void Start()
    {
        _spawnPosition = transform.position;
        Destroy(gameObject, maxLifetime);
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, _spawnPosition) > maxDistance)
            Destroy(gameObject);
    }
}