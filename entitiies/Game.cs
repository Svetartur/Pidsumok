using System;
using System.Collections.Generic;
using System.Text;

namespace Pidsumok.entitiies
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int MinPlayers { get; set; }
        public int MaxPlayers { get; set; }
        public List<Session> Sessions { get; set; } = new();
    }
}
