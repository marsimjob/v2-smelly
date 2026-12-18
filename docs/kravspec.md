# Kravspec: försenade uppgifter

## Problemet
Ett team på åtta personer använder uppgiftsappen varje dag. Deadlines missas hela tiden,
och ingen märker det förrän kunden ringer och är arg. Appen visar dessutom uppgifter som
försenade samma dag som de ska vara klara, så teamet har slutat lita på listan.

## Mål
Färre missade deadlines.
- **Nuläge:** ca 40 % av uppgifterna blir inte klara i tid
- **Mål:** högst 15 %
- **Tidsram:** inom fyra veckor
- **Mätning:** datum då uppgiften markerades klar jämförs med förfallodatumet

*Siffrorna kommer från lektionsmaterialet och ska bekräftas med Sara.*

## Frågor till Sara
Ingen intervju genomförd. Alla svar är obesvarade.
1. Vad gör ni när ni inte följer listan?
2. Vilka uppgifter brukar bli sena?
3. Vilken tid på dagen gäller förfallodatumet?
4. Har alla uppgifter ett förfallodatum?
5. Vilken tidszon följer förfallodatumet?
6. Hur länge är det okej att vänta på att listan laddas?
7. Hur många uppgifter har teamet, och hur många använder appen samtidigt?
8. Om en månad, vad hade du sett som en förbättring i resultat?

## User stories
### US-1
Som teammedlem vill jag se vilka uppgifter som är försenade, så att jag kan agera innan kunden ringer.

- **AK-1.1:** Givet en uppgift med förfallodatum idag, när klockan är 09:00, så visas den inte som försenad.
- **AK-1.2:** Givet en uppgift med förfallodatum igår, när klockan är 00:00 idag, så visas den som försenad.
- **AK-1.3:** Givet en uppgift som är klar och hade förfallodatum igår, när listan visas, så visas den inte som försenad.
- **AK-1.4:** Givet en uppgift som inte är klar och saknar förfallodatum, när listan visas, så visas den inte som försenad.

## Use case: se försenade uppgifter
**Huvudflöde**
1. Teammedlemmen öppnar listan över försenade uppgifter.
2. Appen tar fram uppgifter som inte är klara och vars förfallodatum har passerat.
3. Appen visar dem.
4. Teammedlemmen ser vad som behöver göras.

**Alternativt flöde**
- 3a. Inga uppgifter är försenade, så appen visar "Inga försenade uppgifter".

**Undantag**
- 2a. API:t svarar inte, så appen visar "Kunde inte hämta uppgifterna. Försök igen."
  Den visar inte en tom lista, eftersom det skulle se ut som att inget är försenat.

## Icke-funktionella krav
- **IK-1:** Listan över försenade uppgifter laddas på högst 200 ms, även när alla åtta i teamet
  använder appen samtidigt. *(Siffra från lektionsmaterialet.)*

## Utanför scope
- Påminnelser och notiser
- Överlämning av uppgifter mellan teammedlemmar

### US-2
Som teamledare vill jag se hur stor andel av uppgifterna som blev klara i tid, så att jag kan se om teamet blir bättre.

- **AK-2.1:** Givet 10 klara uppgifter där 6 blev klara före sitt förfallodatum, när Sara öppnar statistiken, så visas 60 % klara i tid.
- **AK-2.2:** Givet att inga uppgifter är klara, när Sara öppnar statistiken, så visas "Inga klara uppgifter än" i stället för en procentsats.
