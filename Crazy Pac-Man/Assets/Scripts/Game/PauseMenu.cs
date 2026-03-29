using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles the ESC pause menu with Home and Setting buttons.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    Canvas _canvas;
    GameObject _pausePanel;
    bool _isPaused;

    void Update()
    {
        if (GameSession.Instance != null && GameSession.Instance.IsGameOver)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    public void TogglePause()
    {
        _isPaused = !_isPaused;

        if (_isPaused)
        {
            ShowPauseMenu();
        }
        else
        {
            HidePauseMenu();
        }
    }

    void ShowPauseMenu()
    {
        if (_canvas == null)
        {
            var canvasGo = new GameObject("PauseCanvas");
            _canvas = canvasGo.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            BuildPausePanel(_canvas.transform);
        }

        _canvas.gameObject.SetActive(true);
        _pausePanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (GameSession.Instance != null)
            GameSession.Instance.SetPaused(true);
    }

    void HidePauseMenu()
    {
        if (_pausePanel != null)
            _pausePanel.SetActive(false);
        Time.timeScale = 1f;

        if (GameSession.Instance != null)
            GameSession.Instance.SetPaused(false);
    }

    void BuildPausePanel(Transform parent)
    {
        var es = FindObjectOfType<EventSystem>();
        if (es == null)
        {
            var esGo = new GameObject("EventSystem");
            es = esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();
        }

        _pausePanel = CreatePanel(parent);
        CreateTitle(_pausePanel.transform);
        CreateButtons(_pausePanel.transform);
    }

    GameObject CreatePanel(Transform parent)
    {
        var go = new GameObject("PausePanel");
        go.transform.SetParent(parent, false);

        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;

        var bg = go.AddComponent<Image>();
        bg.color = UIPalette.PauseOverlay;
        bg.raycastTarget = true;

        return go;
    }

    void CreateTitle(Transform panel)
    {
        var titleGo = new GameObject("Title");
        titleGo.transform.SetParent(panel, false);

        var rt = titleGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.65f);
        rt.anchorMax = new Vector2(0.5f, 0.75f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(400f, 80f);

        var tmp = titleGo.AddComponent<TextMeshProUGUI>();
        tmp.text = "PAUSED";
        tmp.fontSize = 56;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = UIPalette.MazeCyan;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.outlineWidth = 0.2f;
        tmp.outlineColor = new Color(0f, 0f, 0f, 1f);
        tmp.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
    }

    void CreateButtons(Transform panel)
    {
        float startY = 0.35f;
        float spacing = -0.15f;
        string[] labels = { "Home", "Setting" };
        System.Action[] actions = { OnHomeClicked, OnSettingClicked };

        for (int i = 0; i < labels.Length; i++)
        {
            CreateButton(panel, labels[i], new Vector2(0.5f, startY + i * spacing), actions[i]);
        }
    }

    void CreateButton(Transform panel, string label, Vector2 anchorPos, System.Action onClick)
    {
        var btnGo = new GameObject(label + "Button");
        btnGo.transform.SetParent(panel, false);

        var rt = btnGo.AddComponent<RectTransform>();
        rt.anchorMin = anchorPos;
        rt.anchorMax = anchorPos;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(220f, 60f);

        var btn = btnGo.AddComponent<Button>();
        var img = btnGo.AddComponent<Image>();
        img.color = Color.white;
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.ColorTint;
        btn.colors = UIPalette.PrimaryButtonColors();

        var textGo = new GameObject("Text");
        textGo.transform.SetParent(btnGo.transform, false);

        var textRt = textGo.AddComponent<RectTransform>();
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.sizeDelta = Vector2.zero;

        var tmp = textGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 28;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = UIPalette.TextCream;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");

        btn.onClick.AddListener(() => onClick());
    }

    void OnHomeClicked()
    {
        Time.timeScale = 1f;
        if (GameSession.Instance != null)
            GameSession.Instance.SetPaused(false);
        SceneManager.LoadScene("Menu");
    }

    void OnSettingClicked()
    {
        Debug.Log("Setting clicked - to be implemented");
    }

    void OnDestroy()
    {
        if (_isPaused)
            Time.timeScale = 1f;
    }
}
