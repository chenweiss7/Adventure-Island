using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LivesController : MonoBehaviour, IResettable
{
    [Header("Lives")]
    [SerializeField] private int startingLives = 3;

    [Header("Respawn")]
    [SerializeField] private ResetPosition resetPosition;
    [SerializeField] private float respawnGraceSeconds = 0.25f;

    private int currentLives;
    private bool _respawning;
    private static int _sessionLives = -1;

    public int CurrentLives => currentLives;
    public event Action<int> OnLivesChanged;
    public event Action OnOutOfLives;

    void Awake()
    {
        if (_sessionLives < 0)
            _sessionLives = Mathf.Max(1, startingLives);

        currentLives = _sessionLives;
        GameResetManager.Instance?.Register(this);
    }

    private void OnEnable()
    {
        FruitEffect.OnBonusLifeEarned += HandleBonusLifeEarned;
    }

    private void OnDisable()
    {
        FruitEffect.OnBonusLifeEarned -= HandleBonusLifeEarned;
    }

    void Start()
    {
        NotifyLivesChanged();
    }

    public void LoseLife()
    {
        if (_respawning || currentLives <= 0) return;

        ModifyLives(-1);

        if (currentLives > 0)
        {
            StartCoroutine(ReloadCurrentLevel());
        }
        else
        {
            HandleGameOver();
        }
    }

    public void AddLife(int amount = 1) => ModifyLives(+Mathf.Abs(amount));

    private void HandleBonusLifeEarned() => AddLife();

    public void ResetState()
    {
        currentLives = Mathf.Max(0, startingLives);
        _sessionLives = currentLives;
        NotifyLivesChanged();
        resetPosition?.ResetPlayerPosition();
        _respawning = false;
    }

    private IEnumerator ReloadCurrentLevel()
    {
        _respawning = true;
        FruitEffect.ResetFruitCount();
        yield return new WaitForSecondsRealtime(respawnGraceSeconds);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ModifyLives(int delta)
    {
        int before = currentLives;
        currentLives = Mathf.Clamp(currentLives + delta, 0, 99);
        _sessionLives = currentLives;
        if (currentLives != before) NotifyLivesChanged();
    }

    private void NotifyLivesChanged() => OnLivesChanged?.Invoke(currentLives);

    private void HandleGameOver()
    {
        OnOutOfLives?.Invoke();
        _sessionLives = Mathf.Max(1, startingLives);
        currentLives = _sessionLives;
        FruitEffect.ResetFruitCount();
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
