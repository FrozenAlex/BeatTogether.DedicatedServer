namespace BeatTogether.DedicatedServer.Messaging
{
    public static class GameProtocol
    {
        // CompatibilityVersion.Get() from Quest 1.45.3_30054. Protocol number 9
        // alone does not distinguish this schema from the old 1.40.8 schema.
        public const string CompatibilityVersion = "A31AF687";
    }
}
