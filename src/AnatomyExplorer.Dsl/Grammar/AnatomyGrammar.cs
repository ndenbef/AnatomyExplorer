using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using Pidgin;

using AnatomyExplorer.Dsl.Parsing;
using AnatomyExplorer.Metamodel.Source;

using static Pidgin.Parser;
using static Pidgin.Parser<char>;

namespace AnatomyExplorer.Dsl.Grammar;

internal sealed class AnatomyGrammar
{
    private readonly SourceMap _sourceMap;

    public AnatomyGrammar(SourceMap sourceMap)
    {
        _sourceMap = sourceMap;

        File = Trivia
            .Then(PlatformBlock)
            .Before(Trivia)
            .Before(End);
    }

    // ============================================================
    // 1. POINT D'ENTRÉE
    // ============================================================

    public Parser<char, AnatomyPlatform> File { get; }


    // ============================================================
    // 2. GESTION DES ESPACES ET DES COMMENTAIRES
    // ============================================================

    private Parser<char, Unit> Whitespace =>
        OneOf(' ', '\t', '\r', '\n')
            .ThenReturn(Unit.Value);

    private Parser<char, Unit> LineComment =>
        String("//")
            .Then(AnyCharExcept('\r', '\n').Many())
            .Then(OneOf('\r', '\n').Optional())
            .ThenReturn(Unit.Value);

    private Parser<char, Unit> BlockComment =>
        String("/*")
            .Then(
                Try(
                    Not(String("*/"))
                        .Then(Any)
                ).Many()
            )
            .Before(String("*/"))
            .ThenReturn(Unit.Value);

    private Parser<char, Unit> Trivia =>
        OneOf(
            Whitespace,
            LineComment,
            BlockComment
        )
        .Many()
        .ThenReturn(Unit.Value);


    // ============================================================
    // 3. OUTILS LEXICAUX
    // ============================================================

    private Parser<char, T> Token<T>(Parser<char, T> parser)
    {
        return parser.Before(Trivia);
    }

    private Parser<char, Unit> Keyword(string word)
    {
        return Token(
            Try(
                String(word)
                    .Before(
                        Not(
                            Try(
                                LetterOrDigit.Or(Char('_'))
                            )
                        )
                    )
            )
        ).ThenReturn(Unit.Value);
    }

    private Parser<char, Unit> OpenBrace =>
        Token(Char('{')).ThenReturn(Unit.Value);

    private Parser<char, Unit> CloseBrace =>
        Token(Char('}')).ThenReturn(Unit.Value);

    private Parser<char, Unit> Arrow =>
        Token(String("->")).ThenReturn(Unit.Value);


    // ============================================================
    // 4. IDENTIFIANTS
    // ============================================================

    private Parser<char, string> Identifier =>
        Token(
            Letter
                .Or(Char('_'))
                .Bind(first =>
                    LetterOrDigit
                        .Or(Char('_'))
                        .ManyString()
                        .Select(rest => first + rest)
                )
        )
        .Labelled("identifiant");


    // ============================================================
    // 5. CHAÎNES DE CARACTÈRES
    // ============================================================

    private Parser<char, char> EscapedCharacter =>
        Char('\\')
            .Then(
                OneOf('"', '\\', 'n', 't')
            )
            .Select(character => character switch
            {
                '"' => '"',
                '\\' => '\\',
                'n' => '\n',
                't' => '\t',
                _ => character
            });

    private Parser<char, char> StringCharacter =>
        EscapedCharacter
            .Or(
                AnyCharExcept('"', '\\', '\r', '\n')
            );

    private Parser<char, string> QuotedString =>
        Token(
            Char('"')
                .Then(StringCharacter.ManyString())
                .Before(Char('"'))
        );


    // ============================================================
    // 6. NOMBRES ET BOOLÉENS
    // ============================================================

    private Parser<char, double> Number
    {
        get
        {
            var sign = Char('-')
                .Select(_ => "-")
                .Or(Return(string.Empty));

            var integerPart = Digit.AtLeastOnceString();

            var decimalPart = Char('.')
                .Then(Digit.AtLeastOnceString())
                .Select(value => "." + value)
                .Or(Return(string.Empty));

            return Token(
                sign.Bind(s =>
                    integerPart.Bind(i =>
                        decimalPart.Select(d =>
                            double.Parse(
                                s + i + d,
                                CultureInfo.InvariantCulture
                            )
                        )
                    )
                )
            );
        }
    }

    private Parser<char, bool> Bool =>
        Keyword("true")
            .ThenReturn(true)
            .Or(
                Keyword("false")
                    .ThenReturn(false)
            );


    // ============================================================
    // 7. VALEURS DES ENUMERATIONS
    // ============================================================

    private Parser<char, AnatomyCategory> CategoryValue =>
        OneOf(
            Keyword("ORGAN").ThenReturn(AnatomyCategory.ORGAN),
            Keyword("BONE").ThenReturn(AnatomyCategory.BONE),
            Keyword("TISSUE").ThenReturn(AnatomyCategory.TISSUE),
            Keyword("MUSCLE").ThenReturn(AnatomyCategory.MUSCLE),
            Keyword("OTHER").ThenReturn(AnatomyCategory.OTHER)
        )
        .Labelled("ORGAN, BONE, TISSUE, MUSCLE ou OTHER");

    private Parser<char, RelationType> RelationTypeValue =>
        OneOf(
            Keyword("CONNECTED_TO")
                .ThenReturn(RelationType.CONNECTED_TO),

            Keyword("PART_OF")
                .ThenReturn(RelationType.PART_OF),

            Keyword("LOCATED_IN")
                .ThenReturn(RelationType.LOCATED_IN),

            Keyword("ATTACHED_TO")
                .ThenReturn(RelationType.ATTACHED_TO),

            Keyword("SUPPLIES")
                .ThenReturn(RelationType.SUPPLIES)
        )
        .Labelled(
            "CONNECTED_TO, PART_OF, LOCATED_IN, ATTACHED_TO ou SUPPLIES"
        );


    // ============================================================
    // 8. POSITION DES DÉCLARATIONS
    // ============================================================

    private Parser<char, SourcePos> DeclarationPosition(string keyword)
    {
        return CurrentPos.Before(Keyword(keyword));
    }


    // ============================================================
    // 9. VÉRIFICATION DES DOUBLONS
    // ============================================================

    private static Parser<char, List<T>> EnsureUnique<T>(
        IEnumerable<T> members,
        Func<T, string> getAttributeName,
        string blockName)
    {
        var list = members.ToList();

        var duplicate = list
            .GroupBy(getAttributeName)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicate != null)
        {
            return Fail<List<T>>(
                $"DSL-SYN-002: attribut '{duplicate.Key}' " +
                $"déclaré deux fois dans le bloc '{blockName}'."
            );
        }

        return Return(list);
    }


    // ============================================================
    // 10. BLOC VISUALIZATION
    // ============================================================

    private Parser<char, VisualizationBlockMember>
        VisualizationMemberParser =>
        OneOf(
            Keyword("label")
                .Then(QuotedString)
                .Select(value =>
                    (VisualizationBlockMember)new LabelMember(value)
                ),

            Keyword("color")
                .Then(QuotedString)
                .Select(value =>
                    (VisualizationBlockMember)new ColorMember(value)
                ),

            Keyword("visible")
                .Then(Bool)
                .Select(value =>
                    (VisualizationBlockMember)new VisibleMember(value)
                ),

            Keyword("scale")
                .Then(Number)
                .Select(value =>
                    (VisualizationBlockMember)new ScaleMember(value)
                )
        );

    private Parser<char, Visualization> VisualizationBlock =>
        Keyword("visualization")
            .Then(OpenBrace)
            .Then(VisualizationMemberParser.Many())
            .Before(CloseBrace)
            .Bind(members =>
                EnsureUnique(
                    members,
                    member => member.GetType().Name,
                    "visualization"
                )
                .Select(uniqueMembers =>
                {
                    var visualization = new Visualization();

                    foreach (var member in uniqueMembers)
                    {
                        switch (member)
                        {
                            case LabelMember m:
                                visualization.Label = m.Value;
                                break;

                            case ColorMember m:
                                visualization.Color = m.Value;
                                break;

                            case VisibleMember m:
                                visualization.Visible = m.Value;
                                break;

                            case ScaleMember m:
                                visualization.Scale = m.Value;
                                break;
                        }
                    }

                    return visualization;
                })
            );


    // ============================================================
    // 11. BLOC MODEL
    // ============================================================

    private Parser<char, ModelBlockMember> ModelBlockMemberParser =>
        OneOf(
            Keyword("file")
                .Then(QuotedString)
                .Select(value =>
                    (ModelBlockMember)new FileMember(value)
                ),

            Keyword("format")
                .Then(QuotedString)
                .Select(value =>
                    (ModelBlockMember)new FormatMember(value)
                ),

            Keyword("dimension")
                .Then(QuotedString)
                .Select(value =>
                    (ModelBlockMember)new DimensionMember(value)
                )
        );

    private Parser<char, AnatomicalModel> ModelBlock =>
        Keyword("model")
            .Then(Identifier)
            .Bind(id =>
                OpenBrace
                    .Then(ModelBlockMemberParser.Many())
                    .Before(CloseBrace)
                    .Bind(members =>
                        EnsureUnique(
                            members,
                            member => member.GetType().Name,
                            "model"
                        )
                        .Select(uniqueMembers =>
                        {
                            var model = new AnatomicalModel
                            {
                                Id = id
                            };

                            foreach (var member in uniqueMembers)
                            {
                                switch (member)
                                {
                                    case FileMember m:
                                        model.FilePath = m.Value;
                                        break;

                                    case FormatMember m:
                                        model.Format = m.Value;
                                        break;

                                    case DimensionMember m:
                                        model.Dimension = m.Value;
                                        break;
                                }
                            }

                            return model;
                        })
                    )
            );


    // ============================================================
    // 12. BLOC STRUCTURE
    // ============================================================

    private Parser<char, StructureMember> StructureMemberParser =>
        OneOf(
            Keyword("description")
                .Then(QuotedString)
                .Select(value =>
                    (StructureMember)new StructureDescriptionMember(value)
                ),

            Keyword("category")
                .Then(CategoryValue)
                .Select(value =>
                    (StructureMember)new CategoryMember(value)
                ),

            Keyword("image")
                .Then(QuotedString)
                .Select(value =>
                    (StructureMember)new ImageMember(value)
                ),

            VisualizationBlock
                .Select(value =>
                    (StructureMember)new StructureVisualizationMember(value)
                ),

            ModelBlock
                .Select(value =>
                    (StructureMember)new ModelMember(value)
                )
        );

    private Parser<char, AnatomicalStructure> StructureBlock =>
        DeclarationPosition("structure")
            .Bind(position =>
                Identifier.Bind(id =>
                    QuotedString.Bind(name =>
                        OpenBrace
                            .Then(StructureMemberParser.Many())
                            .Before(CloseBrace)
                            .Bind(members =>
                                EnsureUnique(
                                    members.Where(m => m is not ModelMember),
                                    member => member.GetType().Name,
                                    "structure"
                                )
                                .Select(uniqueMembers =>
                                {
                                    var structure =
                                        new AnatomicalStructure
                                        {
                                            Id = id,
                                            Name = name
                                        };

                                    foreach (var member in uniqueMembers)
                                    {
                                        switch (member)
                                        {
                                            case StructureDescriptionMember m:
                                                structure.Description = m.Value;
                                                break;

                                            case CategoryMember m:
                                                structure.Category = m.Value;
                                                break;

                                            case ImageMember m:
                                                structure.ImagePath = m.Value;
                                                break;

                                            case StructureVisualizationMember m:
                                                structure.Visualization = m.Value;
                                                break;

                                            case ModelMember m:
                                                structure.Models.Add(m.Value);
                                                break;
                                        }
                                    }

                                    _sourceMap.Register(
                                        "structure",
                                        id,
                                        new SourceLocation(
                                            position.Line,
                                            position.Col
                                        )
                                    );

                                    return structure;
                                })
                            )
                    )
                )
            );


    // ============================================================
    // 13. BLOC SYSTEM
    // ============================================================

    private Parser<char, SystemBlockMember> SystemBlockMemberParser =>
        OneOf(
            Keyword("description")
                .Then(QuotedString)
                .Select(value =>
                    (SystemBlockMember)new SystemDescriptionMember(value)
                ),

            StructureBlock
                .Select(value =>
                    (SystemBlockMember)new SystemStructureMember(value)
                )
        );

    private Parser<char, BodySystem> SystemBlock =>
        DeclarationPosition("system")
            .Bind(position =>
                Identifier.Bind(id =>
                    QuotedString.Bind(name =>
                        OpenBrace
                            .Then(SystemBlockMemberParser.Many())
                            .Before(CloseBrace)
                            .Bind(members =>
                                EnsureUnique(
                                    members.Where(
                                        m => m is SystemDescriptionMember
                                    ),
                                    member => member.GetType().Name,
                                    "system"
                                )
                                .Select(uniqueMembers =>
                                {
                                    var system = new BodySystem
                                    {
                                        Id = id,
                                        Name = name
                                    };

                                    foreach (var member in uniqueMembers)
                                    {
                                        switch (member)
                                        {
                                            case SystemDescriptionMember m:
                                                system.Description = m.Value;
                                                break;

                                            case SystemStructureMember m:
                                                system.Structures.Add(m.Value);
                                                break;
                                        }
                                    }

                                    _sourceMap.Register(
                                        "system",
                                        id,
                                        new SourceLocation(
                                            position.Line,
                                            position.Col
                                        )
                                    );

                                    return system;
                                })
                            )
                    )
                )
            );


    // ============================================================
    // 14. DÉCLARATION D'UNE RELATION
    // ============================================================

    private Parser<char, string> RelationDescriptionBlock =>
        OpenBrace
            .Then(
                Keyword("description")
                    .Then(QuotedString)
            )
            .Before(CloseBrace);

    private Parser<char, AnatomicalRelation> RelationDecl =>
        DeclarationPosition("relation")
            .Bind(position =>
                Identifier.Bind(id =>
                    RelationTypeValue.Bind(relationType =>
                        Identifier.Bind(sourceId =>
                            Arrow
                                .Then(Identifier)
                                .Bind(targetId =>
                                    RelationDescriptionBlock
                                        .Select(value => (string?)value)
                                        .Or(Return<string?>(null))
                                        .Select(description =>
                                        {
                                            var relation =
                                                new AnatomicalRelation
                                                {
                                                    Id = id,
                                                    RelationType = relationType,
                                                    SourceId = sourceId,
                                                    TargetId = targetId,
                                                    Description = description
                                                };

                                            _sourceMap.Register(
                                                "relation",
                                                id,
                                                new SourceLocation(
                                                    position.Line,
                                                    position.Col
                                                )
                                            );

                                            return relation;
                                        })
                                )
                        )
                    )
                )
            );


    // ============================================================
    // 15. MEMBRES DE LA PLATEFORME
    // ============================================================

    private Parser<char, PlatformMember> PlatformMemberParser =>
        OneOf(
            Keyword("version")
                .Then(QuotedString)
                .Select(value =>
                    (PlatformMember)new PlatformVersionMember(value)
                ),

            Keyword("description")
                .Then(QuotedString)
                .Select(value =>
                    (PlatformMember)new PlatformDescriptionMember(value)
                ),

            SystemBlock
                .Select(value =>
                    (PlatformMember)new SystemMember(value)
                ),

            RelationDecl
                .Select(value =>
                    (PlatformMember)new RelationMember(value)
                )
        );


    // ============================================================
    // 16. BLOC PRINCIPAL PLATFORM
    // ============================================================

    private Parser<char, AnatomyPlatform> PlatformBlock =>
        Keyword("platform")
            .Then(QuotedString)
            .Bind(name =>
                OpenBrace
                    .Then(PlatformMemberParser.Many())
                    .Before(CloseBrace)
                    .Bind(members =>
                        EnsureUnique(
                            members.Where(
                                m => m is PlatformVersionMember
                                    or PlatformDescriptionMember
                            ),
                            member => member.GetType().Name,
                            "platform"
                        )
                        .Select(uniqueMembers =>
                        {
                            var platform = new AnatomyPlatform
                            {
                                Name = name
                            };

                            foreach (var member in uniqueMembers)
                            {
                                switch (member)
                                {
                                    case PlatformVersionMember m:
                                        platform.Version = m.Value;
                                        break;

                                    case PlatformDescriptionMember m:
                                        platform.Description = m.Value;
                                        break;

                                    case SystemMember m:
                                        platform.Systems.Add(m.Value);
                                        break;

                                    case RelationMember m:
                                        platform.Relations.Add(m.Value);
                                        break;
                                }
                            }

                            return platform;
                        })
                    )
            );
}