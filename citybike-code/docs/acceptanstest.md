# Acceptanstest för CityBike

## US1 Registrera

Scenario: Registrera konto med giltiga uppgifter

  Given en ny kund är 20 år och har e-postadressen anna@example.com
  When kunden registrerar ett konto
  Then skapas kontot och kunden får en bekräftelse

Spårbarhet: US1
Nivå om det automatiseras: systemtest

Scenario: Registrera konto som minderårig

  Given en ny kund är 17 år och har e-postadressen anna@example.com
  When kunden försöker registrera ett konto
  Then nekas registreringen eftersom kunden är under 18 år
  And inget konto skapas

Spårbarhet: US1
Nivå om det automatiseras: systemtest

## US2 Boka och låsa upp

Scenario: Boka och låsa upp en ledig cykel

  Given kunden har ett giltigt konto och cykel 12 har status Available
  When kunden bokar cykel 12
  Then godkänns bokningen och cykeln låses upp

Spårbarhet: US2, B1
Nivå om det automatiseras: integrationstest

Scenario: Boka en cykel som redan är bokad

  Given cykel 12 har status Booked
  When kunden försöker boka cykel 12
  Then visas meddelandet "Cykeln är inte ledig"
  And ingen upplåsning skickas

Spårbarhet: US2, B3
Nivå om det automatiseras: enhetstest

## US3 Se priset

Scenario: Boka en cykel som redan är bokad

  Given cykel 12 har status Booked
  When kunden försöker boka cykel 12
  Then visas meddelandet "Cykeln är inte ledig"
  And ingen upplåsning skickas

Spårbarhet: US2, B3
Nivå om det automatiseras: enhetstest

Scenario: Visa pris för en resa med ogiltig restid

  Given en avslutad resa har den registrerade tiden -5 sekunder
  When kunden försöker se priset för resan
  Then visas ett felmeddelande om att restiden är ogiltig
  And inget pris beräknas

Spårbarhet: US3
Nivå om det automatiseras: systemtest

## US4 Få kvitto

Scenario: Student får kvitto med rabatt

  Given en student har avslutat en resa med ett redan beräknat pris på 100 kr, en registrerad restid på 10 minuter och e-postadressen anna@example.com
  When kunden begär ett kvitto
  Then skickas ett kvitto till anna@example.com
  And kvittot visar restiden 10 minuter, priset 100 kr, studentrabatten 10 kr och beloppet att betala 90 kr

Spårbarhet: US4
Nivå om det automatiseras: integrationstest

Scenario: Kvitto skickas inte till ogiltig e-postadress

  Given kunden har avslutat en resa och har e-postadressen anna.example.com
  When kunden begär ett kvitto
  Then visas ett meddelande om att e-postadressen är ogiltig
  And inget kvitto skickas

Spårbarhet: US4
Nivå om det automatiseras: integrationstest

## US5 Underhåll av cykel

Scenario: Boka en cykel efter avslutat underhåll

  Given cykel 12 har kontrollerats av en tekniker och har status Available
  When kunden försöker boka cykel 12
  Then godkänns bokningen

Spårbarhet: US5
Nivå om det automatiseras: integrationstest

Scenario: Boka en cykel som behöver underhåll

  Given cykel 12 har status Maintenance
  When kunden försöker boka cykel 12
  Then nekas bokningen eftersom cykeln behöver underhåll
  And cykeln låses inte upp

Spårbarhet: US5
Nivå om det automatiseras: integrationstest

## US6 Skydd av kunduppgifter

Scenario: Behörig administratör får se kunduppgifter

  Given administratören har en giltig API-nyckel
  When administratören begär kunduppgifter via GET /api/admin/customers
  Then godkänns anropet med HTTP 200
  And administratören får tillgång till kunduppgifterna

Spårbarhet: US6
Nivå om det automatiseras: integrationstest

Scenario: Obehörig användare försöker se kunduppgifter

  Given användaren saknar API-nyckel
  When användaren begär kunduppgifter via GET /api/admin/customers
  Then nekas anropet med HTTP 401 Unauthorized
  And inga kunduppgifter lämnas ut

Spårbarhet: US6
Nivå om det automatiseras: integrationstest

## Reflektion

Jag tycker att vissa tester behöver köras manuellt för att kontrollera hur systemet fungerar för användaren. Till exempel behöver man kontrollera att det är enkelt att registrera ett konto, boka en cykel och förstå priset som visas efter en resa.

De automatiserade testerna kan kontrollera att rätt resultat returneras, men de visar inte alltid om informationen är tydlig eller om systemet är enkelt att använda.
