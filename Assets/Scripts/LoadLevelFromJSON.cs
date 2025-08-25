using UnityEngine;
using SimpleJSON;

public class LoadLevelFromJSON : MonoBehaviour
{
    [SerializeField] TextAsset _jsonFile;

    private void Start()
    {
        TextAsset jsonData = _jsonFile;

        Debug.Log(jsonData.text);
    }

    public void LoadLevel(string path)
    {
        TextAsset data = Resources.Load(path) as TextAsset;

        Debug.Log(data.text);

        var jsonData = JSON.Parse(data.text);

        Debug.Log(jsonData[0]["StageName"]);

        Debug.Log(jsonData.Count);
    }
}
