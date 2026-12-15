using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public CareerState Career { get; private set; }
    public LevelState CurrentLevel { get; private set; } = new LevelState();
    public Texture2D LastFrame { get; private set; }

    private static readonly Dictionary<string, string> DefaultNext = new()
    {
        { SceneNames.Assembly, SceneNames.Dialogue },
        { SceneNames.Dialogue, SceneNames.Evaluation },
        { SceneNames.Evaluation, SceneNames.Assembly }
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
        {
            return;
        }

        GameObject gameManager = new("GameManager");
        gameManager.AddComponent<GameManager>();
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ApprovalSettings settings = Resources.Load<ApprovalSettings>("ApprovalSettings");
        Career = new CareerState(settings);
        DontDestroyOnLoad(gameObject);
    }

    public void NextScene(bool capture = false)
    {
        string current = SceneManager.GetActiveScene().name;

        if (!DefaultNext.TryGetValue(current, out string next))
        {
            Debug.LogWarning("No next scene defined for: " + current);
            return;
        }

        GoTo(next, capture);
    }

    public void GoTo(string sceneName, bool capture = false)
    {
        if (sceneName == SceneNames.Assembly)
        {
            if (SceneManager.GetActiveScene().name == SceneNames.Evaluation)
            {
                Career.CompleteLevel();
            }

            CurrentLevel = new LevelState();
            ClearLastFrame();
        }

        if (capture)
        {
            StartCoroutine(CaptureThenLoad(sceneName));
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    public void ClearLastFrame()
    {
        if (LastFrame != null)
        {
            Destroy(LastFrame);
            LastFrame = null;
        }
    }

    private IEnumerator CaptureThenLoad(string sceneName)
    {
        yield return new WaitForEndOfFrame();

        ClearLastFrame();
        LastFrame = ScreenCapture.CaptureScreenshotAsTexture();

        SceneManager.LoadScene(sceneName);
    }
}