using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Unshelf.Data.Models;

namespace Unshelf.Data.Services
{
    public class MyJsonSerializer
    {
        private static JsonSerializerOptions Options => new()
        {
            ReferenceHandler = ReferenceHandler.Preserve,
            WriteIndented = true
        };

        // Profiles
        public static void SaveProfiles(List<Profile> profiles, string filename)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filename)!);
            File.WriteAllText(filename, JsonSerializer.Serialize(profiles, Options));
        }

        public static List<Profile> LoadProfiles(string filename)
        {
            if (!File.Exists(filename)) return new List<Profile>();
            return JsonSerializer.Deserialize<List<Profile>>(File.ReadAllText(filename), Options) ?? new List<Profile>();
        }

        // Games
        public static void SaveGames(List<Game> games, string filename)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filename)!);
            File.WriteAllText(filename, JsonSerializer.Serialize(games, Options));
        }

        public static List<Game> LoadGames(string filename)
        {
            if (!File.Exists(filename)) return new List<Game>();
            return JsonSerializer.Deserialize<List<Game>>(File.ReadAllText(filename), Options) ?? new List<Game>();
        }

        // Platforms
        public static void SavePlatforms(List<Platform> platforms, string filename)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filename)!);
            File.WriteAllText(filename, JsonSerializer.Serialize(platforms, Options));
        }

        public static List<Platform> LoadPlatforms(string filename)
        {
            if (!File.Exists(filename)) return new List<Platform>();
            return JsonSerializer.Deserialize<List<Platform>>(File.ReadAllText(filename), Options) ?? new List<Platform>();
        }
    }
}