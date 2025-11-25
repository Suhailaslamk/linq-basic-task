


using ConsoleApp9;
using System.ComponentModel;

List<Persons> people = new List<Persons>();
people.Add(new Persons("suhail", 30, "ottappalam"));
people.Add(new Persons("ashfaque", 80, "calicut"));
people.Add(new Persons("neethu", 70, "ottappalam"));
people.Add(new Persons("safuvan", 50, "venniyoor"));
people.Add(new Persons("thabsheer", 30, "venniyoor"));
people.Add(new Persons("rinsha", 20, "venniyoor"));
people.Add(new Persons("anzil", 10, "venniyoor"));

string chosenCity = "ottappalam";
var result = people
    .Where(x => x.Age > 25 && x.Place == chosenCity)
    .Select(x => new { x.Name, x.Age })
    .ToList();
foreach(var adult in result)
{
    Console.WriteLine($"{adult.Name}- {adult.Age}");
}



