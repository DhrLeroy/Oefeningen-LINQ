//Lijst van ontwikkelaars
using LINQ_Games.Klassen;

List<Ontwikkelaar> ontwikkelaars = Data.Ontwikkelaars();


//lijst van alle games

var games = ontwikkelaars.SelectMany(o => o.Games).ToList();


//lijst van alle personages

var personages = ontwikkelaars.SelectMany(o => o.Games).SelectMany(g => g.Personages).ToList();


//lijst van alle achievements

var achievements = ontwikkelaars.SelectMany(o => o.Games).SelectMany(g => g.Achievements).ToList();


//lijst van de titels van alle games

var titels_games = games.Select(g => g.Titel).ToList();


//lijst van alle personages in een 'Adventure' game

var personages_adventure = games.Where(g => g.Genre.Equals("Adventure", StringComparison.CurrentCultureIgnoreCase)).SelectMany(g => g.Personages).ToList();


//lijst van ontwikkelaars met games met een beoordeling van minstens 9 (op 10)

var ontwikkelaars_rating_9_10 = ontwikkelaars.Where(o => o.Games.Where(g => g.Beoordeling >= 9).ToList().Count > 0).ToList();

//lijst van games met een slechterik (rol = "Slechterik")

var games_slecterik = games.Where(g => g.Personages.Where(p => p.Rol.Equals("Slechterik", StringComparison.CurrentCultureIgnoreCase)).ToList().Count > 0).ToList();

//lijst van alle achievements van games van Rockstar Games

var achievements_rockstar = ontwikkelaars.Where(o => o.Naam.Equals("Rockstar Games", StringComparison.CurrentCultureIgnoreCase))
    .SelectMany(o => o.Games).SelectMany(g => g.Achievements).ToList();

//lijst van alle achievements met een moeilijkheidsgraad van minstens 4

var achievements_4 = achievements.Where(a => a.Moeilijkheidsgraad >= 4).ToList();


//lijst van alle games met Mario (personage)

var games_mario = games.Where(g => g.Personages.Where(p => p.Naam.Equals("mario", StringComparison.CurrentCultureIgnoreCase)).ToList().Count > 0).ToList();


//lijst van games met minstens 3 achievements

var games_3_achievements = games.Where(g => g.Achievements.Count >= 3).ToList();

//lijst van minderjarige personages

var minderjarige_personages = personages.Where(p => p.Leeftijd < 18).ToList();


//lijst van games met meerdere speelbare personages

var games_speelbaar_personage = games.Where(g => g.Personages.Where(p => p.IsSpeelbaar).ToList().Count > 0).ToList();


//lijst van ontwikkelaars die games in het Pools hebben uitgebracht

var ontwikelaars_pools = ontwikkelaars.Where(o => o.Games.Where(g => g.Talen.Contains("Pools")).ToList().Count > 0).ToList();


// semester 2


//de gemiddelde leeftijd van alle personages


//lijst van alle games, gesorteerd eerst op genre en dan op beoordeling.


//de gemiddelde leeftijd van alle personages in games van Bethesda Game Studios


//de gemiddelde leeftijd van alle helden (rol = "Held")


//het spel met het grootste verschil in leeftijd tussen de helden en de slechteriken (enkel als die er zijn)


//geef alle talen die voorkomen in games (zonder duplicaten).


//toon van alle games de ratio van de geheime en niet geheime achievements (bv.: 60% geheim, 40% niet geheim)


//toon de titels van de top 3 best beoordeelde games


//toon de langste game per ontwikkelaar


//toon alle games met minstens één achievement van moeilijkheidsgraad 5


//sorteer alle games op rating (hoog naar laag), vervolgens op aantal achievements (hoog naar laag) en tenslotte op aantal personages (van laag naar hoog)



//Groepeer games per genre en toon per genre (toon het genre) de titels van de games na elkaar


//Geef per genre de gemiddelde beoordeling, gesorteerd van hoog naar laag.


//Geef de namen van alle speelbare personages uit games met een beoordeling > 9, gesorteerd op leeftijd.


//Geef per ontwikkelaar het totaal aantal achievements van al hun games, gesorteerd van hoog naar laag.


//Geef alle genres die voorkomen in games met een beoordeling > 8, zonder duplicaten, alfabetisch.


//Geef per franchise het gemiddelde van de speeltijd (in uren).


//Geef de top 3 beste games (geen gedeelde plaatsen o.b.v. beoordeling), gesorteerd op beoordeling van hoog naar laag


//Geef de top 3 beste games (met gedeelde plaatsen o.b.v. beoordeling), gesorteerd op beoordeling van hoog naar laag


//Groepeer de games per platform en toon in welke talen er allemaal games worden aangeboden


//Groepeer de games per genre en toon per genre de laagste en hoogste beoordeling van een game in dit genre.


//Groepeer de personages per leeftijdcategorie (0-10, 11-20, 21-30, ...) en toon per leeftijdscategorie de namen 'Helden'.


Console.WriteLine();
Console.WriteLine();