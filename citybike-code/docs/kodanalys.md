# Kodanalys av CityBike.Core

## Före

Antal varningar: 52 träffar i byggutskriften (kan innehålla dubbletter).

Antal olika varningsregler: 10.

## Prioritering

### CS8602 – Möjlig null-referens

Regel-id: CS8602

Var: TripLogger.cs, rad 10.

Vad det betyder:
Metoden Describe använder customerName.Trim() utan att först kontrollera
om customerName är null. Det kan göra att programmet kraschar.

Beslut: Åtgärda.

Skäl:
Jag vill rätta detta eftersom det kan orsaka ett riktigt fel när
programmet körs. Jag behöver bestämma hur metoden ska hantera
ett namn som saknas.

### CA1031 – För generell undantagshantering

Regel-id: CA1031

Var: TripLogger.cs, rad 21.

Vad det betyder:
Metoden ParseSeconds använder catch (Exception), vilket innebär att
den fångar alla vanliga undantag. Det kan göra att andra fel döljs.

Beslut: Åtgärda.

Skäl:
Jag vill använda int.TryParse() i stället eftersom det är ett enklare
och tydligare sätt att kontrollera om en text kan omvandlas till ett tal.

### CA2201 – För generell undantagstyp

Regel-id: CA2201

Var: TripLogger.cs, rad 29.

Vad det betyder:
Metoden Fail kastar ett vanligt Exception, vilket är en för generell
undantagstyp. Det gör det svårare att förstå vilken typ av fel som inträffat.

Beslut: Åtgärda.

Skäl:
Jag vill använda InvalidOperationException i stället eftersom det
tydligare beskriver att en operation inte kan genomföras.

### CA1051 – Publikt fält

Regel-id: CA1051

Var: TripLogger.cs, rad 5.

Vad det betyder:
LastMessage är ett publikt fält som andra delar av programmet
kan ändra direkt. Det gör det svårare att kontrollera värdet.

Beslut: Åtgärda.

Skäl:
Jag vill göra om LastMessage till en egenskap med private set.
Då kan andra delar av programmet läsa värdet, men bara
TripLogger kan ändra det.

### CS0219 – Oanvänd variabel

Regel-id: CS0219

Var: TripLogger.cs, rad 9.

Vad det betyder:
Variabeln unused får värdet 5 men används aldrig.
Den fyller därför ingen funktion i programmet.

Beslut: Åtgärda.

Skäl:
Jag vill ta bort variabeln eftersom den inte behövs.
Det gör koden lite renare och tar bort en onödig varning.

### CA1305 – Kulturberoende formatering

Regel-id: CA1305

Var: TripLogger.cs, rad 11 och 19.

Vad det betyder:
Metoderna string.Format och int.Parse använder datorns
språkinställningar om ingen kultur anges. Det kan göra att
resultatet blir olika beroende på vilken dator programmet körs på.

Beslut: Åtgärda.

Skäl:
Jag vill använda CultureInfo.InvariantCulture för att få
ett konsekvent beteende oavsett datorns språkinställningar.

### CA1822 – Metoden kan vara static

Regel-id: CA1822

Var: Bland annat PriceCalculator.cs och TripLogger.cs.

Vad det betyder:
Vissa metoder använder inga instansvariabler och skulle därför
kunna vara static.

Beslut: Sänka allvarlighetsgraden till suggestion.

Skäl:
Metoderna fungerar redan som de ska. Att ändra dem till static
skulle kräva ändringar i befintliga anrop och tester.
Jag väljer därför att behålla dem som instansmetoder och
behandla regeln som ett förslag i stället för en varning.

## Efter

### Resultat efter kodanalysen

Efter att jag rättat varningarna i TripLogger.cs körde jag
kodanalysen igen och sparade resultatet i analys-efter.txt.

**Före** ändringarna hade jag 52 varningsrader i byggloggen.
**Efter** ändringarna hade jag 16 varningsrader.

Det är en minskning med 36 varningsrader, ungefär 69 %.
Samma varning kan förekomma flera gånger i byggloggen,
så antalet motsvarar inte nödvändigtvis unika kodproblem.

Jag har bland annat:

- Tagit bort en oanvänd variabel (CS0219).
- Lagt till hantering av null (CS8602).
- Ersatt try-catch med TryParse (CA1031).
- Bytt till InvalidOperationException (CA2201).
- Ändrat ett publikt fält till en property (CA1051).
- Använt CultureInfo.InvariantCulture (CA1305).
- Sänkt allvarlighetsgraden för CA1822 till suggestion
  och dokumenterat varför.

Jag kontrollerade även att CS8602 inte längre förekommer
i analys-efter.txt.

Efter ändringarna körde jag testerna och alla 42 tester
blev godkända.

## Kodtäckning

### Resultat före och efter

Jag började med att mäta kodtäckningen med Coverlet och
ReportGenerator.

Den totala kodtäckningen i CityBike.Core var först 89,4 %.

De två klasser som hade lägst kodtäckning var:

- TripLogger: 55,5 %
- PriceCalculator: 72,7 %

Jag undersökte TripLogger och såg att metoderna ParseSeconds()
och Fail() saknade tester.

Därför lade jag till tre nya tester:

- Ett som kontrollerar att ParseSeconds() kan omvandla text
  till ett heltal.
- Ett som kontrollerar att ogiltig text ger resultatet 0.
- Ett som kontrollerar att Fail() kastar rätt undantag.

Efter ändringarna ökade antalet tester från 42 till 45.

Jag körde sedan kodtäckningen igen och fick följande resultat:

- Total kodtäckning: 95,4 %
- TripLogger: 100 %
- PriceCalculator: 72,7 %
- Grentäckning totalt: 98 %

När jag undersökte PriceCalculator såg jag att metoden
Calculate() redan hade 100 % rad- och grentäckning.

De tre rader som saknade täckning var konstanter.
Eftersom const-värden hanteras vid kompileringen behöver
de inte köras som vanliga kodrader.

Jag valde därför att inte lägga till fler tester enbart
för att öka procentsatsen.

Resultatet visar att de nya testerna förbättrade
kodtäckningen och att det är viktigt att undersöka
vad siffrorna faktiskt betyder.

### Resultat före och efter

Jag började med att mäta kodtäckningen med Coverlet och
ReportGenerator.

Den totala kodtäckningen i CityBike.Core var först 89,4 %.

De två klasser som hade lägst kodtäckning var:

- TripLogger: 55,5 %
- PriceCalculator: 72,7 %

Jag undersökte TripLogger och såg att metoderna ParseSeconds()
och Fail() saknade tester.

Därför lade jag till tre nya tester:

- Ett som kontrollerar att ParseSeconds() kan omvandla text till ett heltal.
- Ett som kontrollerar att ogiltig text ger resultatet 0.
- Ett som kontrollerar att Fail() kastar rätt undantag.

Efter ändringarna ökade antalet tester från 42 till 45.

Jag körde sedan kodtäckningen igen och fick följande resultat:

- Total kodtäckning: 95,4 %
- TripLogger: 100 %
- PriceCalculator: 72,7 %
- Grentäckning totalt: 98 %

När jag undersökte PriceCalculator såg jag att metoden
Calculate() redan hade 100 % rad- och grentäckning.

De tre rader som saknade täckning var konstanter.
Eftersom const-värden hanteras vid kompileringen behöver
de inte köras som vanliga kodrader.

Jag valde därför att inte lägga till fler tester enbart
för att öka procentsatsen.

Resultatet visar att de nya testerna förbättrade
kodtäckningen och att det är viktigt att undersöka
vad siffrorna faktiskt betyder.

### Resultat före och efter

Jag började med att mäta kodtäckningen med Coverlet och
ReportGenerator.

Den totala kodtäckningen i CityBike.Core var först 89,4 %.

De två klasser som hade lägst kodtäckning var:

- TripLogger: 55,5 %
- PriceCalculator: 72,7 %

Jag undersökte TripLogger och såg att metoderna ParseSeconds()
och Fail() saknade tester.

Därför lade jag till tre nya tester:

- Ett som kontrollerar att ParseSeconds() kan omvandla text
  till ett heltal.
- Ett som kontrollerar att ogiltig text ger resultatet 0.
- Ett som kontrollerar att Fail() kastar rätt undantag.

Efter ändringarna ökade antalet tester från 42 till 45.

Jag körde sedan kodtäckningen igen och fick följande resultat:

- Total kodtäckning: 95,4 %
- TripLogger: 100 %
- PriceCalculator: 72,7 %
- Grentäckning totalt: 98 %

När jag undersökte PriceCalculator såg jag att metoden
Calculate() redan hade 100 % rad- och grentäckning.

De tre rader som saknade täckning var konstanter.
Eftersom const-värden hanteras vid kompileringen behöver
de inte köras som vanliga kodrader.

Jag valde därför att inte lägga till fler tester enbart
för att öka procentsatsen.

Resultatet visar att de nya testerna förbättrade
kodtäckningen och att det är viktigt att undersöka
vad siffrorna faktiskt betyder.

## Reflektion

Jag har fått en bättre förståelse för hur kodanalys kan hjälpa mig att hitta problem som jag kanske inte hade upptäckt själv. Flera av varningarna i TripLogger var ganska enkla att rätta, men det var ändå viktigt att förstå varför de uppstod. Jag lärde mig också att alla varningar inte behöver åtgärdas direkt, utan att man ibland kan motivera varför en regel får lägre prioritet.

När jag undersökte kodtäckningen såg jag att TripLogger saknade tester för flera metoder. Genom att lägga till tre nya tester ökade den totala kodtäckningen från 89,4 % till 95,4 %. Jag upptäckte också att låg kodtäckning inte alltid betyder att tester saknas, som i PriceCalculator där det var konstanterna som påverkade resultatet. Det viktigaste jag tar med mig är att kodanalys och kodtäckning är bra hjälpmedel, men att jag också behöver förstå resultaten och inte bara försöka få så höga siffror som möjligt.
