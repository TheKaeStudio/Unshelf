using System.Collections.Generic;
using Unshelf.Data.Models;
using Unshelf.Registry;

namespace Unshelf.Data.Services
{
    public static class DataService
    {
        private static string GamesPath
            => System.IO.Path.Combine(MyAppParamManager.DataFolderPath, "games.json");
        private static string ProfilesPath
            => System.IO.Path.Combine(MyAppParamManager.DataFolderPath, "profiles.json");
        private static string PlatformsPath
            => System.IO.Path.Combine(MyAppParamManager.DataFolderPath, "platforms.json");

        // Games
        public static List<Game> LoadGames()
            => MyJsonSerializer.LoadGames(GamesPath);

        public static void SaveGames(List<Game> games)
            => MyJsonSerializer.SaveGames(games, GamesPath);

        public static void AddGame(Game game)
        {
            var games = LoadGames();
            game.Id = games.Count > 0 ? games[^1].Id + 1 : 1;
            games.Add(game);
            SaveGames(games);
        }

        public static void UpdateGame(Game game)
        {
            var games = LoadGames();
            var index = games.FindIndex(g => g.Id == game.Id);
            if (index >= 0) games[index] = game;
            SaveGames(games);
        }

        public static void DeleteGame(int id)
        {
            var games = LoadGames();
            games.RemoveAll(g => g.Id == id);
            SaveGames(games);
        }

        // Profiles
        public static List<Profile> LoadProfiles()
            => MyJsonSerializer.LoadProfiles(ProfilesPath);

        public static void SaveProfiles(List<Profile> profiles)
            => MyJsonSerializer.SaveProfiles(profiles, ProfilesPath);

        public static void AddProfile(Profile profile)
        {
            var profiles = LoadProfiles();
            profile.Id = profiles.Count > 0 ? profiles[^1].Id + 1 : 1;
            profiles.Add(profile);
            SaveProfiles(profiles);
        }

        // Platforms
        public static List<Platform> LoadPlatforms()
            => MyJsonSerializer.LoadPlatforms(PlatformsPath);

        public static void SavePlatforms(List<Platform> platforms)
            => MyJsonSerializer.SavePlatforms(platforms, PlatformsPath);
    }
}