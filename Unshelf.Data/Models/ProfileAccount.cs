using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Unshelf.Data.Models
{
    public class ProfileAccount
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string ProfileUrl { get; set; }
        public string PlatformId { get; set; }
        public Platform Platform { get; set; }
    }
}
