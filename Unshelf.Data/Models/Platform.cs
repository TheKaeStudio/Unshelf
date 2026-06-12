using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Unshelf.Data.Models
{
    public class Platform
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? LogoPath { get; set; }
        public string? Color { get; set; }
        public string? Url { get; set; }
    }
}
