using System;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

[Table("Scoreboard")]
public class Scoreboard
{
    [PrimaryKey, AutoIncrement] public int id {get; set;}
    public string username {get; set;}
    public DateTime date {get; set;} = DateTime.Today;
    public int wave {get; set;}
    public int score {get; set;}
}
