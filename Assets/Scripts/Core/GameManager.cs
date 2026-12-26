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
    public TransitionId CurrentTransition { get; private set; }
    public string TransitionTarget { get; private set; }

    private struct FlowStep
    {
        public string Next;
        public TransitionId Transition;

        public FlowStep(string next, TransitionId transition)
        {
            Next = next;
            Transition = transition;
        }
    };


    private static readonly Dictionary<string, FlowStep> Flow = new()
    {
    { SceneNames.MainMenu, new FlowStep(SceneNames.Assembly, TransitionId.Intro) },
    { SceneNames.Assembly, new FlowStep(SceneNames.Dialogue, TransitionId.ToDialogue) },
    { SceneNames.Dialogue, new FlowStep(SceneNames.Evaluation, TransitionId.ToEvaluation) },
    { SceneNames.Evaluation, new FlowStep(SceneNames.Professors, TransitionId.None) },
    { SceneNames.Professors, new FlowStep(SceneNames.Assembly, TransitionId.EndDay) }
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

    public void NextScene()
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        if (!Flow.TryGetValue(currentSceneName, out FlowStep step))
        {
            Debug.LogError("No flow step defined for scene " + currentSceneName);
            return;
        }

        if (currentSceneName == SceneNames.Professors)
        {
            Career.CompleteLevel();
        }

        if (step.Transition == TransitionId.None)
        {
            GoTo(step.Next);
        }
        else
        {
            CurrentTransition = step.Transition;
            TransitionTarget = step.Next;
            GoTo(SceneNames.Transition);
        }
    }

    public void GoTo(string sceneName, bool capture = false)
    {
        if (sceneName == SceneNames.Assembly)
        {
            CurrentLevel = new LevelState();
            ClearLastFrame();
        }

        if (capture)
        {
            ClearLastFrame();
            StartCoroutine(CaptureThenLoad(sceneName));
        }
        else
        {
            StartCoroutine(FadeThenLoad(sceneName));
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
        LastFrame = ScreenCapture.CaptureScreenshotAsTexture();
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeThenLoad(string sceneName)
    {
        yield return ScreenFader.Instance.FadeTo(1f);
        SceneManager.LoadScene(sceneName);
    }

    public void RestartGame()
    {
        Career = new CareerState(Resources.Load<ApprovalSettings>("ApprovalSettings"));
        CurrentTransition = TransitionId.None;
        TransitionTarget = null;
        GoTo(SceneNames.Assembly);
    }

    public void SetLastFrame(Texture2D frame)
    {
        ClearLastFrame();
        LastFrame = frame;
    }

    public void GoToImmediate(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}