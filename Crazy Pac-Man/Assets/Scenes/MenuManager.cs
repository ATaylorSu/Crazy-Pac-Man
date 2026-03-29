using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] Button playButton;

    void Start()
    {
        ApplyMenuTheme();
        if (playButton != null)
            playButton.onClick.AddListener(StartGame);
    }

    /// <summary>
    /// Aligns Menu scene with UIPalette (mood board: nav + buttons + backdrop).
    /// </summary>
    static void ApplyMenuTheme()
    {
        var cam = Camera.main;
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = UIPalette.MenuBackdrop;
        }

        foreach (var btn in FindObjectsOfType<Button>(true))
        {
            var img = btn.GetComponent<Image>();
            if (img != null)
                img.color = Color.white;
            btn.colors = UIPalette.PrimaryButtonColors();
        }
    }

    void OnDestroy()
    {
        if (playButton != null)
            playButton.onClick.RemoveListener(StartGame);
    }

    void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
