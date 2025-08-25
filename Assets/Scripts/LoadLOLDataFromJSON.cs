using UnityEngine;
using SimpleJSON;

public class LoadLOLDataFromJSON : MonoBehaviour
{
    [SerializeField] TextAsset _jsonFile;

    public void LoadRandomData()
    {
        TextAsset data = _jsonFile;

        var jsonData = JSON.Parse(data.text);

        int rnd = Random.Range(0, jsonData.Count);

        Debug.Log(jsonData[rnd]["Name"]);
        Debug.Log(jsonData[rnd]["HP"]);
        Debug.Log(jsonData[rnd]["MP"]);
        Debug.Log(jsonData[rnd]["AD"]);
    }
}
