using System;
using System.Linq;
using Pidgin;
using AnatomyExplorer.Dsl.Grammar;
using AnatomyExplorer.Metamodel.Source;

namespace AnatomyExplorer.Dsl.Parsing;

public sealed class AnatomyParser : IAnatomyParser
{
    /// <summary>
    /// Analyse le texte DSL, construit le modèle
    /// et résout les références entre les structures.
    /// </summary>
    public DslParseResult Parse(string source)
    {
        // 1. Une source null est traitée comme une chaîne vide.
        source ??= string.Empty;

        // 2. Création de la table des positions dans le fichier.
        var map = new SourceMap();

        // 3. Construction de la grammaire.
        var grammar = new AnatomyGrammar(map);

        // 4. Exécution du parseur sur le texte fourni.
        var result = grammar.File.Parse(source);

        // 5. Si l'analyse échoue, convertir l'erreur en diagnostic.
        if (!result.Success)
        {
            return DslParseResult.Fail(
                ToDiagnostic(result.Error!)
            );
        }

        // 6. Récupération de la plateforme construite.
        var platform = result.Value;

        // 7. Résolution des références entre les structures.
        platform.ResolveReferences();

        // 8. Retourner le modèle et sa table des positions.
        return DslParseResult.Ok(platform, map);
    }

    /// <summary>
    /// Convertit une erreur Pidgin en diagnostic DSL.
    /// </summary>
    private static DslDiagnostic ToDiagnostic(ParseError<char> error)
    {
        // Position exacte de l'erreur dans le fichier.
        var line = error.ErrorPos.Line;
        var column = error.ErrorPos.Col;

        // Déterminer le caractère inattendu ou la fin du fichier.
        var unexpected = error.Unexpected.HasValue
            ? $"'{error.Unexpected.Value}'"
            : "fin du fichier";

        // Récupérer les éléments attendus par le parseur.
        var expected = string.Join(
            ", ",
            error.Expected.Select(item => item.ToString())
        );

        // Construire le message d'erreur.
        string message;

        if (!string.IsNullOrWhiteSpace(error.Message))
        {
            message = error.Message;
        }
        else if (!string.IsNullOrWhiteSpace(expected))
        {
            message =
                $"Erreur de syntaxe : élément inattendu {unexpected}. " +
                $"Éléments attendus : {expected}.";
        }
        else
        {
            message =
                $"Erreur de syntaxe : élément inattendu {unexpected}.";
        }

        // Les erreurs de doublons sont identifiées séparément.
        var code = message.StartsWith(
            "DSL-SYN-002",
            StringComparison.Ordinal
        )
            ? "DSL-SYN-002"
            : "DSL-SYN-001";

        return new DslDiagnostic(
            code,
            message,
            line,
            column
        );
    }
}