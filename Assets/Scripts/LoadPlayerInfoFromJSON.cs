using UnityEngine;

public class LoadPlayerInfoFromJSON : MonoBehaviour
{
    [SerializeField] TextAsset _playerInfoJSON;

    private void Start()
    {
        var playerInfo = PlayerInfo.CreateFromJSON(_playerInfoJSON.text);

        Debug.Log($"Name: {playerInfo.Name}");
        Debug.Log($"Level: {playerInfo.Level}");
        Debug.Log($"Health: {playerInfo.Health}");
    }
}
