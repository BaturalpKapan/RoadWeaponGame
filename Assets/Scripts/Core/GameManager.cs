using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance != null && Instance != this){
          Destroy(gameObject);
          return;
        }

        Instance = this;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
          
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnDestroy(){
      if (Instance == this){
        Instance = null;
      }
  }

    public void GameOver(){
      if(CurrentState != GameState.Playing){
          return;
      }
      CurrentState = GameState.GameOver;
      gameOverPanel.SetActive(true);
      Time.timeScale = 0f;
    }

    public void PauseGame(){
      if(CurrentState != GameState.Playing){
        return;
      }
      CurrentState = GameState.Paused;
      Time.timeScale = 0f;
    }

    public void ResumeGame(){
      if(CurrentState != GameState.Paused){
        return;
      }
      CurrentState = GameState.Playing;
      Time.timeScale = 1f;
    }
}
