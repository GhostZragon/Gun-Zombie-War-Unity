public readonly struct ShowDamageTextEvent : IGameEvent
{
    public DamageTextData Data { get; }

    public ShowDamageTextEvent(DamageTextData data)
    {
        Data = data;
    }
}