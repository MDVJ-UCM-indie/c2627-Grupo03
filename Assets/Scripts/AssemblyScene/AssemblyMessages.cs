using System;
using System.Threading;
using UnityEngine;
using Yarn.Unity;

public class AssemblyMessages : MonoBehaviour
{
    [SerializeField] private DialogueRunner _runner;
    private CancellationTokenSource _cancellationTokenSource;
    private int _lastRequest;

    public void Show(string node)
    {
        Run(node);
    }

    public void ShowText(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        _runner.VariableStorage.SetValue("$messageText", text);
        Run("AssemblyMessage");
    }

    public void StopNow()
    {
        CancelCurrent();
        _runner.Stop();
    }

    private async void Run(string node)
    {
        int request = ++_lastRequest;
        CancelCurrent();

        try
        {
            await WaitUntilFree();

            if (request != _lastRequest)
            {
                return;
            }

            await Play(node);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private async Awaitable WaitUntilFree()
    {
        while (_cancellationTokenSource != null)
        {
            await Awaitable.NextFrameAsync(_cancellationTokenSource.Token);
        }
    }

    private async Awaitable Play(string node)
    {
        _cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);

        try
        {
            await _runner.RunDialogue(node, _cancellationTokenSource.Token);
        }
        finally
        {
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
        }
    }
    private void CancelCurrent()
    {
        _cancellationTokenSource?.Cancel();
    }
}