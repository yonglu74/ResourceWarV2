namespace ResourceWarV2
{
    /// <summary>
    /// Mining squad state
    /// </summary>
    public enum SquadState
    {
        Idle,      // 空闲，在基地等待
        MovingTo,  // 前往资源点
        Mining,    // 采集中
        Returning, // 返回基地
        Unloading  // 卸货中
    }
}
