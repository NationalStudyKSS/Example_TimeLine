using UnityEditor;
using UnityEngine;

public class BatchRename : ScriptableWizard
{
    [SerializeField] string _baseName = "MyObject";
    [SerializeField] int _startNum = 0;
    [SerializeField] int _increment = 1;

    [MenuItem("Tools/Batch Rename/Rename...")]

    static void CreateWizard()
    {
        ScriptableWizard.DisplayWizard<BatchRename>("Batch Rename", "Rename");
    }

    private void OnEnable()
    {
        // 활성화 될 때
        UpdateSelectionHelper();
    }

    private void OnSelectionChange()
    {
        // 선택이 바뀔 때
        UpdateSelectionHelper();
    }

    void UpdateSelectionHelper()
    {
        helpString = "";

        if (Selection.objects != null)
        {
            helpString = $"선택된 오브젝트 수 : {Selection.objects.Length}";
        }
    }

    private void OnWizardCreate()
    {
        UpdateSelectionHelper();

        if(Selection.objects == null || Selection.objects.Length == 0)
        {
            Debug.LogWarning("선택된 오브젝트가 없습니다.");
            return;
        }

        int currentNum = _startNum;

        for(int i = 0; i < Selection.objects.Length; i++)
        {
            Selection.objects[i].name = $"{_baseName}_{currentNum}";
            currentNum += _increment;
        }
    }
}