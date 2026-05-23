using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Unshelf.Data.Enums;

namespace Unshelf.Data.Models
{
    public class Profile
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string AvatarPath { get; set; }
        public string PasswordHash { get; set; }

        public DateTime LastActivity { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime BirthdayDate { get; set; }

        public List<ProfileAccount> Accounts { get; set; } = new List<ProfileAccount>();

        public List<Game> CompletedGames => GameProgresses
            .Where(gp => gp.Status == GameStatus.Completed)
            .Select(gp => gp.Game)
            .ToList();
        public List<Game> RecentGames { get; set; } = new List<Game>();
        public List<Game> FavoriteGames { get; set; } = new List<Game>();
        public List<GameProgress> GameProgresses { get; set; } = new List<GameProgress>();
    }
}
