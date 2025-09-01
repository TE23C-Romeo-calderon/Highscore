using System.Data;

List<string> highScores = [];
Console.WriteLine("Write the highscore");
string hScore = Console.ReadLine();
Console.WriteLine("Write your name");
string name = Console.ReadLine();

highScores.Add($"{hScore} {name}");
highScores.Add("15000 Christian L");
highScores.Add("10000 Martin");

for (int i = 0; i < highScores.Count; i++)
{
    Console.WriteLine(highScores[i]);

}

// Console.WriteLine(highScores[1]);

Console.ReadLine();