using Zonnestelsel___Select__SelectMany__Where;

var asteroides = File.ReadAllLines("all_asteroids.csv").Skip(1).Select(a => new Asteroide(a)).ToList();

var planeten = File.ReadAllLines("planets.csv").Skip(1).Select(p => new Planeet(p)).ToList();

var planeten_dict = planeten.ToDictionary(p => p.Naam, p => p);
var manen = File.ReadAllLines("moons.csv").Skip(1).Select(m => new Maan(m, planeten_dict)).ToList();

//LINQ-oefeningen: Where, Select en SelectMany
//Deel 1 – Where: gegevens filteren

// Oefening 1.1 – Grote planeten: Maak een lijst met alle planeten waarvan de diameter groter is dan 50.000 km.
var oef_1_1 = planeten
    .Where(p => p.DiameterInKm.HasValue && p.DiameterInKm.Value > 50000)
    .ToList();

// Oefening 1.2 – Kleine asteroïden: Maak een lijst met alle asteroïden waarvan de diameter kleiner is dan 1 km. Hou rekening met asteroïden waarvan de diameter onbekend is. (HasValue)

var oef_1_2 = asteroides
    .Where(a => a.DiameterInKm.HasValue && a.DiameterInKm.Value < 1)
    .ToList();

// Oefening 1.3 – Potentieel gevaarlijke asteroïden: Maak een lijst met alle asteroïden die als potentieel gevaarlijk (IsPotentieelGevaarlijk) worden beschouwd.

var oef_1_3 = asteroides
    .Where(a => a.IsPotentieelGevaarlijk)
    .ToList();

// Oefening 1.4 – Manen met een bekende diameter: Maak een lijst met alle manen waarvan de diameter gekend is en groter is dan 100 km.

var oef_1_4 = manen.
    Where(m => m.DiameterInKm.HasValue && m.DiameterInKm.Value > 100)
    .ToList();

// Oefening 1.5 – Planeten met veel manen: Maak een lijst met alle planeten die minstens 10 manen hebben.

var oef_1_5 = planeten
    .Where(p => p.Manen.Count >= 10)
    .ToList();

// Oefening 1.6 – Aardbaan kruisende asteroïden: Maak een lijst met alle asteroïden die de aardbaan kruisen én een diameter hebben die groter is dan 1 km.

var oef_1_6 = asteroides
    .Where(a => a.IsAardebaanKruisend && a.DiameterInKm.HasValue && a.DiameterInKm.Value > 1)
    .ToList();

// Oefening 1.7 - Planeten met een lange omlooptijd: Maak een lijst met alle planeten waarvan de omlooptijd langer is dan 1000 dagen.

var oef_1_7 = planeten
    .Where(p => p.OmlooptijdInDagen > 1000).ToList();

// Oefening 1.8 - Grote asteroïden: Maak een lijst met alle asteroïden met een diameter tussen 100 en 500 km.

var oef_1_8 = asteroides
    .Where(a => a.DiameterInKm.HasValue && a.DiameterInKm.Value <= 500 && a.DiameterInKm.Value >= 100).ToList();

// Oefening 1.9 - Manen van Mars: Maak een lijst met alle manen die bij Mars horen.

var oef_1_9 = planeten
    .Where(p => p.Naam.Equals("mars", StringComparison.CurrentCultureIgnoreCase))
    .SelectMany(p => p.Manen).ToList();

// Oefening 1.10 - Planeten met kleine manen: Maak een lijst met alle planeten die minstens één maan hebben met een diameter kleiner dan 100 km.

var oef_1_10 = planeten.
    Where(p => p.Manen.
                    Where(m => m.DiameterInKm.HasValue && m.DiameterInKm.Value < 100).
                    Count() > 0
    ).ToList();

// Oefening 1.11 – Asteroïden met een korte omlooptijd: Maak een lijst met alle asteroïden waarvan de omlooptijd korter is dan 1000 dagen en waarvan de diameter groter is dan 10 km.

var oef_1_11 = asteroides
    .Where(a => a.OmlooptijdInDagen < 1000 && a.DiameterInKm.HasValue && a.DiameterInKm.Value > 10).ToList();

// Oefening 1.12 - Potentieel gevaarlijke asteroïden: Maak een lijst met alle asteroïden die potentieel gevaarlijk zijn, maar de aardbaan niet kruisen.

var oef_1_12 = asteroides
    .Where(a => a.IsPotentieelGevaarlijk && !a.IsAardebaanKruisend).ToList();

// Oefening 1.13 - Planeten zonder manen: Maak een lijst met alle planeten die geen enkele maan hebben.

var oef_1_13 = planeten.Where(p => p.Manen.Count == 0).ToList();

// Deel 2 – Select: gegevens omvormen
//Bij deze oefeningen maak je nieuwe resultaten op basis van bestaande objecten. Je hoeft dus niet noodzakelijk de volledige objecten te behouden.

// Oefening 2.1 – Namen van planeten: Maak een lijst met uitsluitend de namen van alle planeten.

var oef_2_1 = planeten.Select(p => p.Naam).ToList();

// Oefening 2.2 – Omlooptijden: Maak een lijst met de omlooptijden van alle planeten, uitgedrukt in jaren in plaats van dagen. Gebruik hiervoor 365,25 dagen per jaar.

var oef_2_2 = planeten.Select(p => $"{p.Naam}: {Math.Round(p.OmlooptijdInDagen / 365.25, 1)} jaar").ToList();

// Oefening 2.3 – Namen en diameters: Maak een lijst waarin je voor elke planeet de naam en diameter bewaart.
// Zorg ervoor dat je resultaat per planeet zowel de naam als de diameter bevat.

var oef_2_3 = planeten.Select(p => new PlaneetBeperkteInfo(p.Naam, p.DiameterInKm.Value)).ToList();

// Oefening 2.4 – Diameter in meter: Maak een lijst met de diameters van alle asteroïden, uitgedrukt in meter. Asteroïden waarvan de diameter onbekend is, moeten niet in het resultaat voorkomen.

var oef_2_4 = asteroides.Where(a => a.DiameterInKm.HasValue).Select(a => a.DiameterInKm.Value * 1000).ToList();

// Oefening 2.5 – Informatie over de manen: Maak een lijst met tekstregels in de volgende vorm:
// Io heeft een diameter van 3643.2 km.
// Phobos heeft een diameter van 22.2 km.
// Gebruik de naam en diameter van elke maan. Laat manen zonder gekende diameter weg.

var oef_2_5 = manen.Where(m => m.DiameterInKm.HasValue).Select(m => $"{m.Naam} heeft een diamter van {m.DiameterInKm.Value} km.").ToList();

// Oefening 2.6 – Overzicht van planeten: Maak een lijst met voor elke planeet een tekstregel in de volgende vorm:
// Jupiter - 139822 km - 95 manen
// Earth - 12742.0168 km - 1 maan
// Gebruik de eigenschappen van de planeet en het aantal manen.

var oef_2_6 = planeten.Select(p => $"{p.Naam} - {p.DiameterInKm.Value} km - {p.Manen.Count} {(p.Manen.Count == 1 ? "maan" : "manen")}").ToList();

// Oefening 2.7 - Planetaire namen: Maak een lijst met de namen van alle planeten, maar zorg ervoor dat alle namen in hoofdletters staan.

var oef_2_7 = planeten.Select(p => p.Naam.ToUpper()).ToList();

// Oefening 2.8 - Asteroïden in meters: Maak een lijst met de diameters van alle asteroïden, uitgedrukt in meter.
// Asteroïden waarvan de diameter niet gekend is, moeten niet in de lijst voorkomen.

var oef_2_8 = asteroides.Where(a => a.DiameterInKm.HasValue).Select(a => a.DiameterInKm.Value * 1000);

// Oefening 2.9 - Omlooptijden in jaren: Maak een lijst met de omlooptijden van alle planeten, uitgedrukt in jaren. Gebruik 365,25 dagen per jaar.

var oef_2_9 = planeten.Select(p => p.OmlooptijdInDagen / 365.25).ToList();

// Oefening 2.10 - Maanoppervlakte: Maak een lijst met de geschatte oppervlakte van elke maan in km². De oppervlakte van een bol bereken je als volgt: oppervlak = 4 x Pi x straal²

var oef_2_10 = manen.
    Where(m => m.DiameterInKm.HasValue).
    Select(m => $"{m.Naam}: {4 * Math.PI * Math.Pow(m.DiameterInKm.Value / 2, 2)}").ToList();

// Oefening 2.11 - Manen met planeet: Maak een lijst van alle manen, met tussen haakjes de naam van de planeet en hun positie tot de planeet t.o.v. de andere manen).
// Bijvoorbeeld:²
// Io (1ste maan van Jupiter)
// Europa (2de maan van Jupiter)

var oef_2_11 = manen.Select(m => $"{m.Naam} ({m.Volgnummer}{(m.Volgnummer == 1 ? "ste" : "de")} maan van {m.Planeet.Naam})");

// Oefening 2.12 - Maak een lijst van alle planeten, met hierbij hun gemiddelde volume t.o.v. het totale volume met al haar manen. De volume van een bal bereken je als volgt: 4/3 x Pi x straal³
// Bijvoorbeeld:
// Earth: 98,01%


var oef_2_12 = planeten.Select(p =>
{
    var volume_planeet = (4.0 / 3) * Math.PI * Math.Pow(p.GemiddeldeStraalInKm.Value, 3);

    var volume_manen = 0.0;
    foreach (var maan in p.Manen)
    {
        if (maan.GemiddeldeStraalInKm.HasValue)
            volume_manen += (4.0 / 3) * Math.PI * Math.Pow(maan.GemiddeldeStraalInKm.Value, 3);
    }

    var verhouding = Math.Round((volume_planeet / (volume_manen + volume_planeet)) * 100, 2);
    if (volume_manen == 0)
        verhouding = 100;


    return $"{p.Naam}: {verhouding}%";
}).ToList();

Console.WriteLine();



// Deel 3 – SelectMany: geneste collecties combineren
// Bij deze oefeningen werk je met de lijst Manen die aanwezig is in elk planeetobject.
// Het doel is om gegevens uit meerdere collecties samen te brengen in één resultaat.

// Oefening 3.1 – Alle manen: Maak één lijst met alle manen van alle planeten. Je resultaat mag dus geen lijst van lijsten zijn.
var oef_3_1 = planeten.SelectMany(p => p.Manen).ToList();

// Oefening 3.2 – Namen van alle manen: Maak één lijst met de namen van alle manen van alle planeten.

var oef_3_2 = planeten.SelectMany(p => p.Manen).Select(m => m.Naam).ToList();

// Oefening 3.3 – Alle manen met een grote diameter: Maak één lijst met alle manen waarvan de diameter groter is dan 500 km. Je mag hierbij niet eerst een afzonderlijke lijst per planeet maken.

var oef_3_3 = planeten.SelectMany(p => p.Manen).Where(m => m.DiameterInKm.HasValue && m.DiameterInKm.Value > 500).ToList();

// Oefening 3.4 – Planeten en hun manen: Maak een lijst met tekstregels waarin je telkens de naam van de planeet en de naam van de bijbehorende maan vermeldt.
// Bijvoorbeeld:
// Earth - Earth_moon
// Mars - Phobos
// Mars - Deimos
// Jupiter - Io

var oef_3_4 = planeten.SelectMany(m => m.Manen).Select(m => $"{m.Planeet.Naam} - {m.Naam}").ToList();

// Oefening 3.5 – Aantal grote manen per planeet: Maak een lijst met voor elke planeet het aantal manen met een diameter groter dan 500 km.
// Bijvoorbeeld:
// Earth: 0
// Mars: 0
// Jupiter: ...
// Je moet hiervoor de manen van elke planeet afzonderlijk verwerken.

var oef_3_5 = planeten.Select(p => $"{p.Naam}: {p.Manen.Where(m => m.DiameterInKm.HasValue && m.DiameterInKm.Value > 500).ToList().Count}").ToList();

// Oefening 3.6 – Manen van grote planeten: Maak één lijst met alle manen van planeten met een diameter groter dan 50.000 km.
// Je resultaat bevat uitsluitend de maanobjecten, niet de planeetobjecten.

// Deel 4 – Combinatieoefeningen

// Oefening 4.1 – Grote asteroïden: Maak een lijst met de namen van alle asteroïden met een diameter groter dan 100 km.

var oef4_1 = asteroides.
    Where(a => a.DiameterInKm.HasValue
                    && a.DiameterInKm.Value > 100).
    Select(a => a.Naam).ToList();

// Oefening 4.2 – Gevaarlijke asteroïden: Maak een lijst met tekstregels voor alle potentieel gevaarlijke asteroïden.
// Vermeld per asteroïde de naam en diameter.

var oef_4_2 = asteroides.Where(a => a.IsPotentieelGevaarlijk).Select(a => $"{a.Naam}: {(a.DiameterInKm.HasValue ? a.DiameterInKm.Value : 0)} km").ToList();

// Oefening 4.3 – Planeten met grote manen: Maak een lijst met de namen van alle planeten die minstens één maan hebben met een diameter groter dan 1000 km.
// Een planeet mag maar één keer in het resultaat voorkomen.

var oef_4_3 = planeten.Where(p => p.Manen.Where(m => m.DiameterInKm.HasValue && m.DiameterInKm.Value > 1000).ToList().Count > 1).Select(p => p.Naam).ToList();

// Oefening 4.4 – Alle bekende maanoppervlakken: Maak een lijst met de namen van alle manen met een gekende diameter, afkomstig van planeten die minstens vijf manen hebben.

var oef_4_4 = planeten.Where(p => p.Manen.Count >= 5).SelectMany(p => p.Manen).Where(m => m.DiameterInKm.HasValue).Select(m => m.Naam).ToList();

// Oefening 4.5 – Asteroïden en planeten: Maak een lijst met de namen van alle planeten en asteroïden die een diameter groter dan 10.000 km hebben.
// Zorg ervoor dat beide soorten hemellichamen in één lijst terechtkomen.

var oef_4_5 = asteroides.OfType<Hemellichaam>().ToList();
oef_4_5.AddRange(planeten.OfType<Hemellichaam>().ToList());
oef_4_5 = oef_4_5.Where(h => h.DiameterInKm.HasValue && h.DiameterInKm.Value > 10000).ToList();

// Oefening 4.6 – Ruimtevaartcatalogus: Maak een lijst met tekstregels voor alle hemellichamen (planeten, manen en asteroïden) met een gekende diameter groter dan 1000 km.
// Vermeld telkens:
// - De naam.
// - De diameter.
// - Het soort hemellichaam.
// Bijvoorbeeld:
// Earth - 12742 km - Planeet
// Io - 3643.2 km - Maan
// Ceres - 939.4 km - Asteroïde

var oef_4_6 = planeten.OfType<Hemellichaam>().ToList();
oef_4_6.AddRange(asteroides.OfType<Hemellichaam>());
oef_4_6.AddRange(manen.OfType<Hemellichaam>());
var oef_4_6_s = oef_4_6.
    Where(hl => hl.DiameterInKm.HasValue && hl.DiameterInKm.Value > 1000).
    Select(hl => $"{hl.Naam} - {hl.DiameterInKm.Value} km - {hl.GetType().Name}").ToList();


// Oefening 4.7 - Per planeet de verhouding van de diameter van de manen en de planeet. Bv. Earth. Verhouding diameter manen/planeet: 27,27%

var oef_4_7 = planeten
    .Select(p =>
{
    var planeet_diameter = p.DiameterInKm.Value;

    var manen_diameter = 0.0;
    foreach (var maan in p.Manen.Where(m => m.DiameterInKm.HasValue).Select(m => m.DiameterInKm.Value))
        manen_diameter += maan;

    return $"{p.Naam}: {Math.Round(manen_diameter / planeet_diameter * 100,1)}%";
}).ToList();

Console.WriteLine();