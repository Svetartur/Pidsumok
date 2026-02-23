using System;
using System.Collections.Generic;
using System.Text;

namespace Pidsumok.entitiies
{
    public class Session
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public Game Game { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public DateTime Date { get; set; }
        public int DurationMinutes { get; set; }
    }
}
