const string Filepath = "..\\..\\..\\data\\tours.csv";

List<Tour> tours = [];
using StreamReader reader = new (Filepath);
_ = reader.ReadLine();
while (!reader.EndOfStream) tours.Add(new(reader.ReadLine()!));

Console.WriteLine($"1. Feladat: Túrák száma : {tours.Count} db.");
int totalParticipants = tours.Sum(t => t.Participants);
Console.WriteLine($"2. Feladat: Résztvevők száma : {totalParticipants} fő.");
var longest = tours.MaxBy(t=>t.Distance);
Console.WriteLine($"3. Feladat: Leghosszabb túra: {longest.Name} ({longest.Distance:0.0} km)");
double averageDistance = tours.Average(t => t.Distance);
Console.WriteLine($"4. Feladat: Átlagos túra távolság: {averageDistance:0.0} km");
bool over30 = tours.Any(t => t.Distance > 30);
if(over30)
{
    Console.WriteLine("5.  Volt olyan túra, amelyen 30 főnél többen vettek részt.");
}
else
{
    Console.WriteLine("5. Feladat:  Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
}
Console.WriteLine("6. Feladat: a legfeljebb 10 km es turak:");
var shortTours = tours.Where(t => t.Distance <= 10);
foreach (var tour in shortTours)
{
    Console.WriteLine($" \t{tour.Name}: ({tour.Distance:0.0} km)");
}
Console.WriteLine("7.Feladat: hEGYSEGENKENT A turak szama");
var byMountain = tours
    .GroupBy(t => t.Mountain)
    .OrderByDescending(g => g.Count())
    .ThenBy(g => g.Key);
foreach (var group in byMountain) 
{
    Console.WriteLine($" \t{group.Key}: {group.Count()} db");
}
Console.WriteLine("9. Turavezettookent megtett leghosszabb túra:");
var byGuide = tours
    .GroupBy(t => t.Distance)
    .OrderByDescending(g => g.Key);
foreach (var group in byGuide) 
{
    var top = group.MaxBy(t => t.Distance)!;
    Console.WriteLine($"\t{group.Key}: {top.Name} ({top.Distance:0.0} km)");
}
