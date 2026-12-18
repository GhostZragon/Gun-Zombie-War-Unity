using System;
using UnityEngine;

public sealed class AreaManager
{
    private readonly LevelService level;
    private readonly CharacterController player;
    private readonly Action onAreaStarted;
    private bool cleared;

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
        gate.SetActive(false);
    }

    private void EnterNextArea()
    {
        Debug.Log("[AreaManager] player go next area");
        level.GetExitGate(CurrentIndex).SetActive(true);
        CurrentIndex++;
        cleared = false;
        onAreaStarted();
    }
}
