using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    public int Score { get; private set; }
    public int Health { get; private set; } = 3;
    public int CoinsCollected { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }

    public const int MaxHealth = 3;
    const float HurtCooldownSeconds = 1.25f;

    float _hurtCooldown;
    TextMeshProUGUI _scoreText;
    TextMeshProUGUI _coinsText;
    TextMeshProUGUI _healthText;
    GameObject _endScreenRoot;
    TextMeshProUGUI _endMessageText;

    void Awake()
    {
        Instance = this;
        Health = MaxHealth;
        CoinsCollected = 0;
    }

    void Update()
    {
        if (_hurtCooldown > 0f)
            _hurtCooldown -= Time.deltaTime;
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
    }

    public void BindHud(TextMeshProUGUI scoreText, TextMeshProUGUI coinsText, TextMeshProUGUI healthText)
    {
        _scoreText = scoreText;
        _coinsText = coinsText;
        _healthText = healthText;
        RefreshHud();
    }

    public void BindEndScreen(GameObject endScreenRoot, TextMeshProUGUI endMessage)
    {
        _endScreenRoot = endScreenRoot;
        _endMessageText = endMessage;
        if (_endScreenRoot != null)
            _endScreenRoot.SetActive(false);
    }

    public void RegisterCoinCollected()
    {
        if (IsGameOver)
            return;
        CoinsCollected++;
        RefreshHud();
    }

    public void AddScore(int amount)
    {
        if (IsGameOver || amount <= 0)
            return;
        Score += amount;
        RefreshHud();
    }

    public void TakeDamage(int damage)
    {
        if (IsGameOver || damage <= 0 || _hurtCooldown > 0f)
            return;
        Health = Mathf.Max(0, Health - damage);
        _hurtCooldown = HurtCooldownSeconds;
        RefreshHud();
        if (Health <= 0)
            EndGameLose();
    }

    public void ReachGoal()
    {
        if (IsGameOver)
            return;
        // Player must collect every coin before the goal is valid.
        if (CoinsCollected < GameSceneBootstrap.TotalCoins)
        {
            Debug.Log("Collect all coins before reaching the goal!");
            return;
        }
        IsGameOver = true;
        FreezePlayerMotion();
        ShowEndScreen("Game Victory");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void EndGameLose()
    {
        if (IsGameOver)
            return;
        IsGameOver = true;
        FreezePlayerMotion();
        ShowEndScreen("Game Over");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ShowEndScreen(string message)
    {
        if (_endMessageText != null)
            _endMessageText.text = message;
        if (_endScreenRoot != null)
            _endScreenRoot.SetActive(true);
    }

    static void FreezePlayerMotion()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p == null || !p.TryGetComponent<Rigidbody>(out var rb))
            return;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    // Called by the "Try Again" button
    public static void TryAgain()
    {
        Time.timeScale = 1f;
        if (Instance != null)
            Instance.SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Called by the "Home" button
    public static void ReturnHome()
    {
        Time.timeScale = 1f;
        if (Instance != null)
            Instance.SetPaused(false);
        SceneManager.LoadScene("Menu");
    }

    void RefreshHud()
    {
        if (_scoreText != null)
            _scoreText.text = $"Score: {Score}";

        if (_coinsText != null)
            _coinsText.text = $"Coins: {CoinsCollected}/{GameSceneBootstrap.TotalCoins}";

        if (_healthText == null)
            return;

        string hpColor = Health >= 3 ? "#66FF88" : Health == 2 ? "#FFDD44" : "#FF4444";
        string lostColor = "#444444";

        string filled = new string('*', Health);
        string empty = new string('-', MaxHealth - Health);

        _healthText.text =
            $"<size=48><color={hpColor}>HP  {Health}  /  {MaxHealth}</color></size>\n" +
            $"<size=52><color={hpColor}>{filled}</color><color={lostColor}>{empty}</color></size>\n" +
            "<size=24><color=#CCCCCC>Esc: pause</color></size>";
    }
}
