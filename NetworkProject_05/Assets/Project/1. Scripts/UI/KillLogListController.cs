using System.Collections.Generic;
using UnityEngine;

public class KillLogListController : MonoBehaviour
{
    [SerializeField] private KillLogSlotController[] _killLogSlots;
    [SerializeField] private float _time;
    private Queue<KillLogSlotController> _unusedQueue = new();
    private Queue<KillLogSlotController> _usedQueue = new();

    private void Awake() => Init();
    private void Start() => BindPlayerDeadEvents();
    private void OnDestroy() => UnbindPlayerDeadEvents();

    public void AddKillLog(KillData killData)
    {
        KillLogSlotController killLogSlot;

        if (_unusedQueue.Count == 0)
        {
            killLogSlot = _usedQueue.Dequeue();
        }
        else
        {
            killLogSlot = _unusedQueue.Dequeue();
        }
        killLogSlot.InitSlot(killData.KillerId, killData.VictimId, _time, _unusedQueue);
        _usedQueue.Enqueue(killLogSlot);
    }

    private void Init()
    {
        for (int i = _killLogSlots.Length - 1; i >= 0; i--)
        {
            _unusedQueue.Enqueue(_killLogSlots[i]);
            _killLogSlots[i].gameObject.SetActive(false);
        }
    }

    private void BindPlayerDeadEvents()
    {
        PlayerDataManager.Instance.PlayerDead += AddKillLog;
    }

    private void UnbindPlayerDeadEvents()
    {
        if (PlayerDataManager.Instance == null) return;
        PlayerDataManager.Instance.PlayerDead -= AddKillLog;
    }
}
