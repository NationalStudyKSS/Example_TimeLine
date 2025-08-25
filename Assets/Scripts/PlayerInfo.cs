using UnityEngine;

[System.Serializable]
public class PlayerInfo
{
    [SerializeField] string name;
    [SerializeField] int lives;
    [SerializeField] float health;

    public string Name => name;
    public int Level => lives;
    public float Health => health;

    public static PlayerInfo CreateFromJSON(string jsonString)
    {
        return JsonUtility.FromJson<PlayerInfo>(jsonString);
    }
}
