using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KillLogSlotController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _killerNameText;
    [SerializeField] TextMeshProUGUI _victimNameText;
    private float _time;
    private Coroutine _coroutine;

    public void InitSlot(ulong killerId, ulong victimId, float time, Queue<KillLogSlotController> unusedQueue)
    {
        if (_coroutine != null) StopCoroutine(_coroutine);

        if (killerId == victimId)
        {
            _killerNameText.text = "Magnetic Field";
        }
        else
        {
            _killerNameText.text = killerId.ToString();
        }
        _victimNameText.text = victimId.ToString();
        _time = time;

        gameObject.SetActive(true);
        transform.SetAsFirstSibling();

        _coroutine = StartCoroutine(ShowKillLogRoutine(unusedQueue));
    }

    private IEnumerator ShowKillLogRoutine(Queue<KillLogSlotController> unusedQueue)
    {
        yield return WaitCache.GetWaitForSeconds(_time);

        gameObject.SetActive(false);
        _coroutine = null;
        unusedQueue.Enqueue(this);
    }
}
