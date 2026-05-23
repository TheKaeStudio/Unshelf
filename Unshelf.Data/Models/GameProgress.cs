using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unshelf.Data.Enums;

namespace Unshelf.Data.Models
{
    public class GameProgress
    {
        public int Id { get; set; }
        public GameStatus Status { get; set; }
        public float HoursPlayed { get; set; }
        public DateTime LastPlayed { get; set; }
        public DateTime? CompletionDate { get; set; }

        public int GameId { get; set; }
        public Game Game { get; set; }

        public int ProfileId { get; set; }

        public List<Objective> Objectives { get; set; } = new List<Objective>();

    }
}
