using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;

namespace AnatomyExplorer.Metamodel.Source
{
    public static class AnatomyJson
    {
        // Configuration JSON partagée dans toute l'application.
        public static JsonSerializerOptions Options { get; } = new JsonSerializerOptions
        {
            // JSON indenté pour faciliter la lecture.
            WriteIndented = true,

            // Noms des propriétés en camelCase.
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,

            // Ignorer les propriétés null lors de la sérialisation.
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,

            // Conserver les caractères Unicode lisibles (accents, etc.).
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,

            // Sérialiser les enums sous forme de chaînes de caractères.
            Converters =
            {
                new JsonStringEnumConverter()
            }
        };

        // Convertir une plateforme C# en JSON.
        public static string Serialize(AnatomyPlatform platform)
        {
            ArgumentNullException.ThrowIfNull(platform);

            return JsonSerializer.Serialize(platform, Options);
        }

        // Convertir un JSON en plateforme C#.
        public static AnatomyPlatform Deserialize(string json)
        {
            var platform = JsonSerializer.Deserialize<AnatomyPlatform>(
                json,
                Options
            );

            if (platform == null)
            {
                throw new InvalidOperationException(
                    "La désérialisation n'a produit aucune plateforme."
                );
            }

            // Reconstruire les références entre les structures anatomiques.
            platform.ResolveReferences();

            return platform;
        }

        // Enregistrer une plateforme dans un fichier JSON.
        public static void Save(AnatomyPlatform platform, string path)
        {
            ArgumentNullException.ThrowIfNull(platform);
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            // Récupérer le dossier parent du fichier.
            string? directory = Path.GetDirectoryName(path);

            // Créer le dossier parent s'il n'existe pas.
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Convertir la plateforme en JSON.
            string json = Serialize(platform);

            // Écrire le fichier en UTF-8 sans BOM.
            File.WriteAllText(
                path,
                json,
                new UTF8Encoding(false)
            );
        }

        // Charger une plateforme depuis un fichier JSON.
        public static AnatomyPlatform Load(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            // Lire le fichier en UTF-8.
            string json = File.ReadAllText(path, Encoding.UTF8);

            // Désérialiser et reconstruire les références.
            return Deserialize(json);
        }
    }
}