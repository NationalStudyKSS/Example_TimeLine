using UnityEngine;

public class InspectorButton : MonoBehaviour
{
#if DEV
    private void Start()
    {
        Debug.Log("Ω√¿€");
    }
#endif

    public void OnClickInspector()
    {
        Debug.Log("Inspector Button Clicked!");
    }
}
