using Films.Classes;
using Films.Data;
using Microsoft.Extensions.DependencyInjection;

List<Reeks> filmReeksen = Data.GetData();



List<string> namen_reeksen = new List<string>();

foreach(var r in filmReeksen)
{
    namen_reeksen.Add(r.Naam);
}
namen_reeksen = filmReeksen.Select(r => r.Naam).ToList();




// alle films

var films = filmReeksen.SelectMany(f => f.Films).ToList();


// alle personages

var personages = films.SelectMany(f => f.Rollen).ToList();


// alle acteurs

var acteurs = personages.SelectMany(p => p.Acteurs).ToList();


// alle personages (naam rol) in de trilogie The Lord of the Rings

var personages_lotr = filmReeksen.Where(f => f.Naam.Equals("The Lord of the Rings", System.StringComparison.CurrentCultureIgnoreCase)).
    SelectMany(f => f.Films).
    SelectMany(f => f.Rollen).
    Select(r => $"{r.Naam}: {string.Join(", ", r.Acteurs.Select(a => $"{a.Voornaam} {a.Naam}"))}").ToList();


// films met Hugo Weaving

var films_hugo_weaving = films.Where(f => f.Rollen.Where(r => r.Acteurs.Where(a => a.Voornaam.Equals("hugo", System.StringComparison.CurrentCultureIgnoreCase) && a.Naam.Equals("weaving", System.StringComparison.CurrentCultureIgnoreCase)).ToList().Count > 0).ToList().Count > 0).ToList();


// films uit de jaren '80 (1980-1989)

var films_80 = films.Where(f => f.Releasejaar - f.Releasejaar % 10 == 1980).ToList();


// filmreeksen met Peter Jackson als regisseur

var filmreeksen_peter_jackson = filmReeksen.Where(f => f.Films.Where(f => f.Regisseur.Equals("peter jackson", System.StringComparison.CurrentCultureIgnoreCase)).ToList().Count > 0).ToList();


// acteurs die Bilbo Baggins speelden

var acteurs_bilbo = acteurs.Where(a => a.Rollen.Where(r => r.Naam.Equals("Bilbo Baggins", System.StringComparison.CurrentCultureIgnoreCase)).ToList().Count > 0).ToList();


// titel (jaar) van films die niet beginnen met 'The'

var films_zonder_the = films.Where(f => !f.Naam.StartsWith("the", System.StringComparison.CurrentCultureIgnoreCase)).Select(f => $"{f.Naam} ({f.Releasejaar})").ToList();


// films die in het begin van een decennium zijn uitgebracht

var films_decennium = films.Where(f => f.Releasejaar % 10 == 0).ToList();


// titels van films met meer dan 2 rollen

var titels_meer_2_rollen = films.Where(f => f.Rollen.Count > 2).Select(f => f.Naam).ToList();


// acteurs wiens achternaam begint met een klinker

var klinkers = new string[] { "A", "E", "U", "I", "O" };
var acteurs_klinker = acteurs.Where(a => klinkers.Contains(a.Naam.Substring(0, 1).ToUpper())).ToList();


// rollen met maar 1 naam (zonder voor- of achternaam)

var rollen_1_naam = personages.Where(p => !p.Naam.Contains(" ")).ToList();


// bestaan er acteurs waarvan de voornaam korter is dan 3 letters?

var acteurs_voornaam_minder_3_letters = acteurs.Where(a => a.Voornaam.Length < 3).ToList().Count > 0;


// zijn alle films in de 20e eeuw uitgekomen?

var alle_films_20e_eeuw = films.Where(f => f.Releasejaar / 100 == 19).ToList().Count == films.Count;


// toon per reeks de titels van de films (bv. Star Wars: A New Hope, The Empire Strikes Back, Return of the Jedi)

var reeks_films = filmReeksen.Select(f => $"{f.Naam}: {string.Join(", ", f.Films.Select(film => film.Naam))}").ToList();


// toon alle film van met Hugo Weaving (acteur)
// dubbel
films_hugo_weaving = films.Where(f => f.Rollen.Where(r => r.Acteurs.Where(a => a.Voornaam.Equals("hugo", System.StringComparison.CurrentCultureIgnoreCase) && a.Naam.Equals("weaving", System.StringComparison.CurrentCultureIgnoreCase)).ToList().Count > 0).ToList().Count > 0).ToList();



// toon alle films van Peter Jackson (regisseur)

var films_peter_jackson = films.
    Where(f => f.Regisseur.Equals("peter jackson", System.StringComparison.CurrentCultureIgnoreCase)).ToList();


// toon alle films van Peter Jackson met Hugo Weaving

var films_peter_jackson_hugo_weaving = films.
    Where(f => f.Regisseur.Equals("peter jackson", System.StringComparison.CurrentCultureIgnoreCase)).
    Where(f => f.Rollen.
            Where(r => r.Acteurs.
                    Where(a => a.Voornaam.Equals("hugo", System.StringComparison.CurrentCultureIgnoreCase) && a.Naam.Equals("weaving", System.StringComparison.CurrentCultureIgnoreCase)).ToList().Count > 0)
            .ToList().Count > 0).
    ToList();


// toon alle rollen van The Hobbit, met per rol de verschillende acteurs die die rol hebben vertolkt (bv. Bilo Baggins: Ian Holm, Martin Freeman). Het kan zijn dat rollen meerdere keren voorkomen met een ander aantal acteurs

var rollen_hobbit = filmReeksen.Where(f => f.Naam.Equals("The hobbit", StringComparison.CurrentCultureIgnoreCase))
    .SelectMany(r => r.Films)
    .SelectMany(f => f.Rollen)
    .Select(r => $"{r.Naam}: {string.Join(", ", r.Acteurs.Select(a => $"{a.Voornaam} {a.Naam}"))}")
    .ToList();

Console.WriteLine();


// 