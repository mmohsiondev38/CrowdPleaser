using UnityEngine;

[DefaultExecutionOrder(-50)]
public class LevelManager : MonoBehaviour
{
    private int totalAgents;
    private int agentsReachedGoal;
    private bool levelEnded;

    private void Awake()
    {
        totalAgents = FindObjectsOfType<Agent>().Length;
        RegisterWithGameManager();
    }

    private void Start()
    {
        RegisterWithGameManager();
    }

    public void AgentReachedGoal()
    {
        if (levelEnded)
        {
            return;
        }

        agentsReachedGoal++;

        if (agentsReachedGoal >= totalAgents)
        {
            levelEnded = true;
            OnLevelEnd();
        }
    }

    public void OnLeveEnd()
    {
        OnLevelEnd();
    }

    public void OnLevelEnd()
    {
        Debug.Log("Level Ended");
    }

    private void RegisterWithGameManager()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterLevelManager(this);
        }
    }
}
