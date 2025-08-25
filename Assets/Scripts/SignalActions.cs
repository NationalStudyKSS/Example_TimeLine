using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;
using Unity.Cinemachine;

public class SignalActions : MonoBehaviour
{
    [SerializeField] Text _targetText;
    [SerializeField] GameObject _timeline;
    [SerializeField] CinemachineSplineDolly _splineDolly;

    string[] _textList = new string[]
    {
        "Hello, welcome to the game!",
        "This is a simple text animation example.",
        "We are using DOTween for smooth text transitions.",
        "Feel free to customize the text and animation duration.",
        "Enjoy your game development journey!"
    };

    int _index = 0;

    private void Start()
    {
        DOTween.Init();
    }

    private void Update()
    {
        if (_splineDolly.CameraPosition > 1f)
        {
            _timeline.SetActive(true);
        }
        
    }

    public void MySignalActions()
    {
        Debug.Log("MySignalAction", gameObject);
    }

    public void PrintScript()
    {
        _targetText.text = "";
        TextScript(_textList[_index]);
        _index++;
    }

    public void TextScript(string text)
    {
        _targetText.DOText(text, 1f).SetEase(Ease.Linear).OnComplete(() => Debug.Log("Text animation complete"));
    }
}
