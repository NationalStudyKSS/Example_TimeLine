using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject _prefab;

    [SerializeField] SpawnManagerScriptableObject _spawnData;

    private void Start()
    {
        SpawnGameObject();
    }

    void SpawnGameObject()
    {
        for(int I = 0; I < _spawnData.SpawnCount; I++)
        {
            GameObject character = Instantiate(_prefab, _spawnData.SpawnPoints[I], Quaternion.identity);
        }
    }
}
