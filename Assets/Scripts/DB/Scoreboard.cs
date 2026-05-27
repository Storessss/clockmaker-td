using System;
using SQLite;

[Table("Scoreboard")]
public class Scoreboard
{
    // Tabella punteggi
    [PrimaryKey, AutoIncrement] public int id {get; set;}
    public string username {get; set;}
    public DateTime date {get; set;} = DateTime.Today;
    public int wave {get; set;}
    public int score {get; set;}
}
