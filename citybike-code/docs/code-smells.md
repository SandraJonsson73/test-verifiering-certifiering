# Code smells i ReceiptHelper

## Före

1. Code smell: Otydliga namn på parametrar och variabler.
   Var: Rad 7 i den ursprungliga ReceiptHelper.cs, samt flera lokala variabler.
   Åtgärd: Byta till tydligare namn, till exempel customerName, seconds och bikeId.

2. Code smell: För många parametrar (Long Parameter List).
   Var: Rad 7 i den ursprungliga ReceiptHelper.cs.
   Åtgärd: Samla parametrarna i en egen klass eller record för att göra metoden enklare att använda.

3. Code smell: Magiska tal (Magic Numbers).
   Var: Rad 26–31 och 39–49 i den ursprungliga ReceiptHelper.cs.
   Åtgärd: Ersätta tal som 60 och rabattsatserna med tydliga konstanter. Kundtypernas siffror ska senare ersättas med en enum.

4. Code smell: Duplicerad kod (Duplicate Code).
   Var: Rad 31–35 i den ursprungliga ReceiptHelper.cs.
   Åtgärd: Använda PriceCalculator för att beräkna priset i stället för att ha samma beräkning på två ställen.

5. Code smell: För lång metod med många ansvarsområden (Long Method).
   Var: Rad 7–68 i den ursprungliga ReceiptHelper.cs.
   Åtgärd: Dela upp Make i mindre metoder för bland annat hälsning, tidsberäkning, rabatt och e-post.

6. Code smell: Onödigt komplicerade villkor (Nested Conditionals).
   Var: Rad 10–24 i den ursprungliga ReceiptHelper.cs.
   Åtgärd: Förenkla kontrollen av kundens namn med string.IsNullOrEmpty().

## Efter

*Vad blev bättre:*

Jag har gjort ReceiptHelper lättare att läsa genom att byta ut otydliga variabelnamn mot tydligare namn. Jag har också ersatt magiska tal med konstanter och delat upp den långa metoden Make i flera mindre metoder.

Jag har ersatt siffrorna för kundtyper med en enum och använder nu PriceCalculator i stället för att räkna ut priset på två olika ställen.

Make har blivit kortare än 30 rader, och alla 41 tester är fortfarande gröna.

*Vad återstår:*

Det finns fortfarande möjlighet att förbättra hur kvittot byggs upp. Till exempel skulle jag kunna använda StringBuilder i stället för att lägga ihop strängar.

*En sak jag medvetet lät vara, och varför:*

Jag valde att behålla de sex parametrarna i Make. Det fungerar som det ska, och att samla dem i en egen klass eller record var ett valfritt steg i övningen. Jag ville först fokusera på att göra den befintliga koden tydligare utan att ändra för mycket på en gång.
