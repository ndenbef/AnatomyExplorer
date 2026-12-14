namespace AnatomyExplorer.Metamodel.Source
{
    public static class ElementKinds
    {
        public const string Platform = "platform";
        public const string System = "system";
        public const string Structure = "structure";
        public const string Relation = "relation";
        public const string Model = "model";

        public static IReadOnlyList<string> All { get; } =
            new[] { Platform, System, Structure, Relation, Model };
    } 
}