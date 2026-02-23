using Pidsumok.entitiies;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pidsumok
{
    private static void SeedDB(BoardGamesDbContext db)
    {
        if (db.Games.Any()) return;

        var games = new List<Game>
    {
        new() { Title = "Catan", Genre = "Strategy", MinPlayers = 3, MaxPlayers = 4 },
        new() { Title = "Dixit", Genre = "Party", MinPlayers = 3, MaxPlayers = 6 },
        new() { Title = "Chess", Genre = "Classic", MinPlayers = 2, MaxPlayers = 2 },
        new() { Title = "Ticket to Ride", Genre = "Strategy", MinPlayers = 2, MaxPlayers = 5 },
        new() { Title = "Uno", Genre = "Card", MinPlayers = 2, MaxPlayers = 10 }
    };

        var members = new List<Member>
    {
        new() { FullName = "Іван Іванов", JoinDate = DateTime.Now.AddMonths(-5) },
        new() { FullName = "Марія Петренко", JoinDate = DateTime.Now.AddMonths(-3) },
        new() { FullName = "Олег Сидоренко", JoinDate = DateTime.Now.AddMonths(-1) },
        new() { FullName = "Анна Коваль", JoinDate = DateTime.Now.AddDays(-10) },
        new() { FullName = "Дмитро Бондар", JoinDate = DateTime.Now.AddDays(-2) }
    };

        db.Games.AddRange(games); 
    db.Members.AddRange(members);
        db.SaveChanges(); 

    var random = new Random();
        var sessions = new List<Session>();
        for (int i = 0; i < 10; i++)
        {
            sessions.Add(new Session
            {
                GameId = games[random.Next(games.Count)].Id,
                MemberId = members[random.Next(members.Count)].Id,
                Date = DateTime.Now.AddDays(-random.Next(1, 30)),
                DurationMinutes = random.Next(30, 180)
            });
        }
        db.Sessions.AddRange(sessions);
        db.SaveChanges();
    }
}
