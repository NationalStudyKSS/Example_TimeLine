using UnityEngine;
using UnityEngine.UIElements;

public class CounterController : MonoBehaviour
{
    [SerializeField] VisualTreeAsset _uiDocumentAsset;
    [SerializeField] UIDocument _uiDocument;
    [SerializeField] Label _counterLabel;
    [SerializeField] Button _clickButton;

    [SerializeField] int _clickCount = 0;

    private void Start()
    {
        _uiDocument = GameObject.Find("UIDocument").GetComponent<UIDocument>();

        VisualElement root = _uiDocument.rootVisualElement;

        _counterLabel = root.Q<Label>("countLabel");
        _clickButton = root.Q<Button>("clickButton");

        _clickButton.clicked += OnClickButton;
    }

    void OnClickButton()
    {
        _clickCount++;
        
        UpdateCountLabel();
    }

    void UpdateCountLabel()
    {
        _counterLabel.text = $"Count: {_clickCount}";
    }
}
