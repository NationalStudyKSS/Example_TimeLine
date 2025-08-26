using UnityEngine;

public class Example_Delegate : MonoBehaviour
{
    public delegate void ScoreUpdateDelegate(int score); // delegate 선언
    public ScoreUpdateDelegate OnScoreUpdated; // delegate 변수 선언

    [SerializeField] int _currentScore = 0;

    private void Start()
    {
        // delegate에 메서드 할당
        OnScoreUpdated += DisplayScore; // += 연산자를 사용하여 메서드 추가
        OnScoreUpdated += ScoreEffect;   // 여러 메서드 추가 가능
        UpdateScore(10); // 점수 업데이트 예시
        UpdateScore(20); // 점수 업데이트 예시
        // delegate에서 메서드 제거
        OnScoreUpdated -= ScoreEffect; // ScoreEffect 메서드 제거
        UpdateScore(30); // 점수 업데이트 예시
    }

    void UpdateScore(int score)
    {
        _currentScore += score;

        OnScoreUpdated?.Invoke(_currentScore);
    }

    void DisplayScore(int score)
    {
        Debug.Log($"Current Score: {score}");
    }

    void ScoreEffect(int score)
    {
        Debug.Log("이펙트 발동");
    }

    void TweenScoreText(int score)
    {
        Debug.Log("점수 텍스트 트윈 애니메이션");
    }

    void TweenScoreTextColor(int score)
    {
        Debug.Log("점수 텍스트 색상 트윈 애니메이션");
    }


}
