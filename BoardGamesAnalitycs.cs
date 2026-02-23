using var connection = new SqliteConnection(connectionString);

string sqlSessions = @"
    SELECT g.Title as GameTitle, m.FullName as MemberName, s.Date, s.DurationMinutes 
    FROM Sessions s
    JOIN Games g ON s.GameId = g.Id
    JOIN Members m ON s.MemberId = m.Id";
 var allSessions = connection.Query(sqlSessions); 
 allSessions.ToList().ForEach(s => Console.WriteLine($"{s.GameTitle} | {s.MemberName} | {s.Date} | {s.DurationMinutes} min")); 

string sqlTopGames = @"
    SELECT g.Title, SUM(s.DurationMinutes) / 60.0 as TotalHours
    FROM Sessions s
    JOIN Games g ON s.GameId = g.Id
    GROUP BY g.Title
    ORDER BY TotalHours DESC
    LIMIT 3";
var topGames = connection.Query(sqlTopGames); 

string sqlMembersRating = @"
    SELECT m.FullName, SUM(s.DurationMinutes) as TotalMinutes
    FROM Sessions s
    JOIN Members m ON s.MemberId = m.Id
    GROUP BY m.FullName
    ORDER BY TotalMinutes DESC";
var memberRating = connection.Query(sqlMembersRating);

DateTime startDate = DateTime.Now.AddMonths(-1);
DateTime endDate = DateTime.Now;
string sqlStats = @"
    SELECT COUNT(*) as TotalSessions, SUM(DurationMinutes) as TotalDuration
    FROM Sessions
    WHERE Date BETWEEN @Start AND @End";
 var stats = connection.QuerySingle(sqlStats, new { Start = startDate, End = endDate });
Console.WriteLine($"Total Sessions: {stats.TotalSessions}, Total Duration: {stats.TotalDuration} min");