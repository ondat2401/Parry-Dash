// UIController.cs
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour {
    public Text stateText;
    void Start() {
        GameManager.Instance.OnStateChanged += OnStateChanged;
        UpdateStateText(GameManager.Instance.State);
    }

    void OnStateChanged(GameState s) {
        UpdateStateText(s);
    }

    void UpdateStateText(GameState s) {
        if (stateText == null) return;
        stateText.text = s.ToString();
    }

    void OnDestroy() {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= OnStateChanged;
    }
}
