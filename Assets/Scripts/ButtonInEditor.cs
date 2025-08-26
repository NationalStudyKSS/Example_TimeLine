using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(InspectorButton)), CanEditMultipleObjects]
public class ButtonInEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        InspectorButton inspectorButton = (InspectorButton)target;

        EditorGUILayout.BeginHorizontal();

        GUILayout.FlexibleSpace();

        if(GUILayout.Button("Click Me", GUILayout.Height(30), GUILayout.Width(200)))
        {
            inspectorButton.OnClickInspector();
        }

        GUILayout.FlexibleSpace();
        EditorGUILayout.EndHorizontal();
    }
}
