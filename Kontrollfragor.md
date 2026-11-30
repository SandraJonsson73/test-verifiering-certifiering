# Kontrollfrågor

## Lektion 1 Övning 2

### Lektion 1 - Övning 2 - Fråga 1

- En resa på 61 sekunder debiteras 12,50 kr i stället för 15 kr. På vilken nivå hittar du felet billigast, och vilket testfall (T-nummer) ligger närmast att fånga det?
- Svar: Felet hittas billigast med ett enhetstest eftersom det handlar om prisberäkningen. T1 ligger närmast eftersom det testar PriceCalculator. Ett nytt test med 61 sekunder skulle kontrollera att tiden avrundas uppåt till två minuter och att priset blir 15 kr.

### Lektion 1 - Övning 2 - Fråga 2

- Vilket av testfallen T1 till T16 var svårast att placera, och mellan vilka två nivåer tvekade du?
- Svar: T10 var svårast att placera eftersom jag först tänkte att det var ett systemtest. Jag tvekade mellan systemtest och acceptanstest, men kom fram till att det är ett acceptanstest eftersom ekonomiansvarig granskar och godkänner kvittot.

## Lektion 2 Övning 1

### Lektion 2 - Övning 1 - Fråga 1

- Nämn ett giltigt skäl för att använda personnummer enligt dataskyddslagen, och förklara om det skälet gäller CityBikes registrering.
- Svar: Personnummer får användas när det finns ett tydligt behov av säker identifiering. För CityBike är det inte självklart att hela personnumret behövs eftersom åldern kan kontrolleras på andra sätt. Företaget bör därför undvika att samla in fler personuppgifter än nödvändigt.

### Lektion 2 - Övning 1 - Fråga 2

- Varför räcker det inte att ändra Users.Status till Inactive när en kund vill avsluta sitt konto?
- Svar: Det räcker inte att ändra status till Inactive eftersom kundens personuppgifter fortfarande finns kvar i databasen. Enligt GDPR artikel 17 har kunden under vissa förutsättningar rätt att få sina uppgifter raderade. CityBike måste därför kunna ta bort uppgifter som inte längre behöver sparas, men får behålla sådant som måste lagras enligt lag.

### Lektion 2 - Övning 1 - Fråga 3

- Vilken testnivå har ett test som kontrollerar att en kundtjänstroll inte kan se kolumnen Personnummer? Motivera.
- Svar: Testet är ett integrationstest eftersom det kontrollerar att API:et, autentiseringen och behörighetskontrollen fungerar tillsammans. En användare med kundtjänstrollen ska inte kunna få tillgång till kundernas personnummer.

## Lektion 2 Övning 2

### Lektion 2 - Övning 2 - Fråga 1

- Varför är CityBike tillverkare av styrenheten, trots att en underleverantör har byggt den?
- Svar: CityBike räknas som tillverkare eftersom styrenheten släpps ut på marknaden under företagets eget varumärke. Därför ansvarar CityBike för att produkten uppfyller tillämpliga EU-krav, även om den har tillverkats av en underleverantör.

### Lektion 2 - Övning 2 - Fråga 2

- Vad händer med behovet av testning när CityBike släpper en ny firmwareversion?
- Svar: När CityBike släpper en ny firmwareversion behöver systemet testas igen. Regressionstester används för att kontrollera att uppdateringen inte har påverkat befintliga funktioner eller säkerheten negativt.

### Lektion 2 - Övning 2 - Fråga 2-3

- Vilket fält i spårbarhetskedjan gör att en inspektör kan lita på ett gammalt testresultat flera år senare?
- Svar: Fältet Resultat som ska sparas är viktigt eftersom det visar när testet genomfördes, vilken programversion som testades och vilka resultat som uppmättes. Tillsammans med den tekniska dokumentationen gör det att testresultatet kan kontrolleras i efterhand.

## Lektion 3 Övning 1

### Lektion 3 - Övning 1 - Fråga 3-1

- Varför skriver du förväntat värde från kravet i stället för från vad koden returnerar?
- Svar: Jag ska använda det förväntade värdet från kravet eftersom testerna ska kontrollera att programmet fungerar som det tänkt. Om jag använder det värde som koden returnerar riskerar vi att missa fel.

### Lektion 3 - Övning 1 - Fråga 3-2

- Varför ska ett test bara ha en Act-del, och vad händer med felsökningen om det har två?
- Svar: Ett test bör bara ha en Act-del för att det ska vara lätt att förstå vad som testas. OM man testar flera olika saker samtidigt kan det bli svårare att hitta felet när testet misslyckas.

### Lektion 3 - Övning 1 - Fråga 3-3

- Vad hade hänt om du hade skrivit 12,50 som förväntat värde i steg 3?
- Svar: Om jag hade skrivit 12,50 kr som förväntat värde hade testet blivit grönt, trots att programmet räknade fel. Då hade jag inte upptäckt felet med avrundningen och programmet hade fortfarande inte följt kraven.

## Lektion 3 övning 2

### Lektion 3 - övning 2 - Fråga 3-1

- Varför är 60 och 61 sekunder bättre testvärden än 30 och 90?
- Svar: 60 och 61 sekunder är bättre testvärden eftersom de ligger precis vid gränsen där priset ändras. Genom att testa båda kan jag upptäcka om programmet räknar fel när en ny minut påbörjas.

### Lektion 3 - övning 2 - Fråga 3-2

- Vad skiljer ett gränsvärde från ett vanligt värde i en ekvivalensklass?
- Svar: Ett gränsvärde ligger precis vid en gräns där programmets beteende kan ändras, medan ett vanligt värde i en ekvivalensklass ligger någonstans inom ett intervall där värdena behandlas på samma sätt. Gränsvärden är extra viktiga eftersom fel ofta uppstår vid gränserna.

### Lektion 3 - övning 2 - Fråga 3-3

- Hur kan ett test som är grönt ändå inte skydda mot fel? Ge ett exempel från PriceCalculator.
- Svar: Ett grönt test betyder att programmet fungerar för just det värdet som testas, men det kan fortfarande finnas fel vid andra värden. I PriceCalculator fungerade de vanliga testerna, men när jag testade med int.MaxValue upptäckte jag ett fel med heltalsöverskridning

## Lektion 4 övning 1

### Lektion 4 - övning 1 - Fråga 4-1

- Vilka rader i ditt första test styr vad ett beroende svarar, och vilken rad kontrollerar att något anropades?
- Svar: Det är Setup() och Returns() som bestämmer vad mockarna ska svara. Verify() används för att kontrollera att en metod har anropats. I mitt första test använder jag Times.Once() för att kontrollera att Unlock(1) anropades exakt en gång.

### Lektion 4 - övning 1 - Fråga 4-2

- Varför verifierar du att Unlock aldrig anropades i B2 till B4, och inte bara att resultatet blev rätt?
- Svar: Jag använder Verify() för att kontrollera att inget upplåsningskommando skickas när bokningen nekas. Det räcker inte att kontrollera att resultatet är rätt, eftersom programmet ändå skulle kunna försöka låsa upp cykeln av misstag.

### Lektion 4 - övning 1 - Fråga 4-3

- Skulle du mocka PriceCalculator i ett test av en klass som använder den? Motivera.
- Svar: Nej, jag skulle normalt inte mocka PriceCalculator eftersom den bara gör beräkningar och inte har några externa beroenden. Det är enklare att använda den riktiga klassen. Mockning passar bättre för exempelvis databaser och externa tjänster.

## Lektion 4 övning 2

### Lektion 4 - övning 2 - Fråga 4-1

- Vilken testnivå har dina tester i CityBike.Api.Tests enligt ISTQB, och varför är det inte systemtest?
- Svar: Testerna i CityBike.Api.Tests är integrationstester eftersom de kontrollerar att API:et fungerar tillsammans med andra delar av systemet. Det är inte systemtester eftersom jag inte testar hela CityBike i en komplett miljö, utan använder en testserver och en databasersättning.

### Lektion 4 - övning 2 - Fråga 4-2

- Varför har du ett separat testprojekt för integrationstesterna?
- Svar: Jag har ett separat testprojekt för integrationstesterna för att hålla isär dem från enhetstesterna. Integrationstesterna behöver en testserver och särskilda beroenden, medan enhetstesterna oftast är enklare och snabbare. Det gör det lättare att organisera och köra testerna.

### Lektion 4 - övning 2 - Fråga 4-3

- Vad skulle behöva ändras för att T3 från lektion 1 (en rad skapas i tabellen Trips i en riktig SQL Server-databas) skulle kunna skrivas?
- Svar: För att testa T3 behöver jag en riktig SQL Server-databas för testning och kod som sparar resor i tabellen Trips. Sedan behöver jag skriva ett integrationstest som kontrollerar att en ny rad verkligen har skapats i databasen.
