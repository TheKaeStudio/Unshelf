using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unshelf.Data.Enums;

namespace Unshelf.Data.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? CoverPath { get; set; }
        public string? BannerPath { get; set; }
        public string? ExePath { get; set; }
        public string? RawgId { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int GridRow {  get; set; }
        public int GridColumn { get; set; }

        public List<Genre> Genres { get; set; } = new List<Genre>();
        public List<GameMode> GameModes { get; set; } = new List<GameMode>();

        public Platform? Platform { get; set; }
        public int PlatformId { get; set; }
    }
}
