using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _quitButton;
    
    [SerializeField] private GameObject _loadingScreen;

    void Start()
    {
        _startButton.onClick.AddListener(OnStart);
        _quitButton.onClick.AddListener(OnQuit);
    }

    private void OnStart()
    {
        _loadingScreen.SetActive(true);
        SceneManager.LoadScene(1);
    }

    private void OnQuit()
    {
        Application.Quit();
    }
}