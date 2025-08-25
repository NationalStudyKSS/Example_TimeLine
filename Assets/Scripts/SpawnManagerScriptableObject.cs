using UnityEngine;

[CreateAssetMenu(fileName = "SpawnManagerScriptableObject", menuName = "Scriptable Objects/SpawnManagerScriptableObject")]
public class SpawnManagerScriptableObject : ScriptableObject
{
    [SerializeField] string _prefabName;
    [SerializeField] int _spawnCount;
    [SerializeField] Vector3[] _spawnPoints;

    public string PrefabName => _prefabName;
    public int SpawnCount => _spawnCount;
    public Vector3[] SpawnPoints => _spawnPoints;
}
