namespace _3902sprint0
{
    /// <summary>
    /// Implemented by AIs that start out as inert, undamageable scenery (e.g. the stone statues)
    /// and are woken up by something else (e.g. the stone boss).
    /// </summary>
    public interface IAwakenable
    {
        /// <summary>True until the awakening sequence has completely finished.</summary>
        bool IsDormant { get; }

        /// <summary>True while the awakening sequence is playing (still dormant, can't be woken twice).</summary>
        bool IsAwakening { get; }

        /// <summary>0 while asleep, rises to 1 over the awakening sequence, stays at 1 once awake.</summary>
        float AwakenProgress { get; }

        void Awaken();
    }
}
