using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    [SerializeField] private Image _healthBar;
    [SerializeField] private TextMeshProUGUI _enemyCountText;

    [SerializeField] private GameObject _completedMenu;
    [SerializeField] private GameObject _failedMenu;

    [SerializeField] private Button _restart1;
    [SerializeField] private Button _restart2;
    
    [SerializeField] private Button _quit1;
    [SerializeField] private Button _quit2;

    private int _enemyCount;
    private int _enemyKilled;

    private void Start()
    {
        UpdateHealth(200, 200);
    }

    private void Awake()
    {
        GameEvents.m_UIHealthUpdate.Register(UpdateHealth);
        GameEvents.EnemySpawned.Register(OnEnemySpawned);
        GameEvents.EnemyKilled.Register(OnEnemyKilled);
        GameEvents.PlayerDied.Register(OnGameFailed);
        
        _restart1.onClick.AddListener(Restart);
        _restart2.onClick.AddListener(Restart);
        
        _quit1.onClick.AddListener(Quit);
        _quit2.onClick.AddListener(Quit);
    }

    private void OnDisable()
    {
        GameEvents.m_UIHealthUpdate.UnRegister(UpdateHealth);
        GameEvents.EnemySpawned.UnRegister(OnEnemySpawned);
        GameEvents.EnemyKilled.UnRegister(OnEnemyKilled);
        GameEvents.PlayerDied.UnRegister(OnGameFailed);
    }
    
    private void Restart()
    {
        SceneManager.LoadScene(1);
    }
    
    private void Quit()
    {
        SceneManager.LoadScene(0);
    }
    
    private void OnEnemyKilled()
    {
        _enemyKilled++;
        OnEnemyCountUpdated();

        if (_enemyKilled >= _enemyCount)
        {
            OnGameCompleted();
        }
    }

    private void OnGameCompleted()
    {
        _completedMenu.SetActive(true);
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void OnGameFailed()
    {
        _failedMenu.SetActive(true);
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    
    private void OnEnemySpawned()
    {
        _enemyCount++;
        OnEnemyCountUpdated();
    }

    private void OnEnemyCountUpdated()
    {
        _enemyCountText.text = $"{_enemyKilled}/{_enemyCount}";
    }
    
    public void UpdateHealth(float currentHealth, float totalHealth)
    {
      _healthBar.fillAmount = currentHealth / totalHealth;
    }
}
