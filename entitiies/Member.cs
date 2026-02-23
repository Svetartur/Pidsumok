using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace Pidsumok.entitiies
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime JoinDate { get; set; }
        public List<Session> Sessions { get; set; } = new();
    }
}
