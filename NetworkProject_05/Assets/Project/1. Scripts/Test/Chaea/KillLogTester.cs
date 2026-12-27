using UnityEngine;

public class KillLogTester : MonoBehaviour
{
    ulong index = 0;

    public void AddKillLog()
    {
        PlayerDataManager.Instance.OnPlayerDead(index, index+1);
        index++;
    }
}
