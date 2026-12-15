namespace AnatomyExplorer.Dsl.Parsing;

public interface IAnatomyParser
{
    DslParseResult Parse(string source);
}