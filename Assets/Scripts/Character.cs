using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] Vector3[] _spawnPoints;

    private void Start()
    {
        transform.position = _spawnPoints[Random.Range(0, _spawnPoints.Length)];
    }
}
