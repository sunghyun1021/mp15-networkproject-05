public struct KillData
{
    public ulong KillerId;
    public ulong VictimId;

    public KillData(ulong killerId, ulong victimId)
    {
        KillerId = killerId;
        VictimId = victimId;
    }
}
