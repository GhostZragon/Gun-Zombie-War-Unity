using System;
using DG.Tweening;
using UnityEngine;

public sealed class AreaManager
{
    private readonly LevelService level;
    private readonly CharacterController player;
    private readonly Action onAreaStarted;
    private bool cleared;
    private Tween gateTween;
    private const float GateDuration = 1.2f;
    private float closedY;

    public int CurrentIndex { get; private set; }

    public AreaManager(LevelService level, CharacterController player, Action onAreaStarted)
    {
        this.level = level;
        this.player = player;
        this.onAreaStarted = onAreaStarted;
    }

    public void ClearCurrent()
    {
        if (cleared) return;
        if (AudioController.Instance)
            AudioController.Instance.PlaySound(SoundName.GP_TaskComplete);

        int next = CurrentIndex + 1;
        if (next >= level.GetAreaCount())
        {
            cleared = true;
            return;
        }

        var gate = level.GetExitGate(CurrentIndex);
        var entry = level.GetEntryTrigger(next);
        if (!gate || !entry)
            Debug.LogError($"Missing exit gate or entry trigger between areas {next} and {next + 1}.");

        cleared = true;
        entry.Init(player, EnterNextArea);
        if (AudioController.Instance)
            AudioController.Instance.PlaySound3D(SoundName.GP_GateOpen, gate.transform.position);
        closedY = gate.transform.position.y;
        gateTween = gate.transform.DOMoveY(closedY - 3.2f, GateDuration)
            .SetDelay(0.3f)
            .SetEase(Ease.InOutSine)
            .SetLink(gate)
            .OnComplete(() => gate.SetActive(false));
    }

    private void EnterNextArea()
    {
        Debug.Log("[AreaManager] player go next area");
        var gate = level.GetExitGate(CurrentIndex);
        gateTween?.Kill();
        gate.SetActive(true);
        gate.transform.DOMoveY(closedY, GateDuration)
            .SetEase(Ease.InOutSine)
            .SetLink(gate);

        CurrentIndex++;
        cleared = false;
        onAreaStarted();
    }
}
