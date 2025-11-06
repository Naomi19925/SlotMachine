[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/P5ltBHJv)
# Slotmachine

> [!TIP]
> - Lees aandachtig onderstaande opgave voor je begint met programmeren
> - Helemaal onderaan vind je een screenshot terug van het gewenste resultaat

![](images/slotmachine.png)

## Spelregels

- Drie rollen, elke rol geeft één van de symbolen: 'A', 'B' of 'C'.
- Kansverdeling per rol:
    - 'A' = 50%
    - 'B' = 35%
    - 'C' = 15%
- Uitbetalingen:
    - AAA ⇒ 10 x inzet
    - BBB ⇒ 20 x inzet
    - CCC ⇒ 50 x inzet
    - Twee opeenvolgende dezelfde ⇒ 2 x inzet (bv. **AA**B, A**BB**, **CC**A, B**CC**, ...)
    - Anders ⇒ 0

> [!NOTE]
> De inzet ('stake') wordt eerst van het saldo afgetrokken. De uitbetaling wordt daarna toegevoegd.

## Vereiste methodes

### Inzet

Maak een methode `CanPlaceBet` met 2 parameters: `decimal credits` en `decimal stake`, die een `boolean`-waarde teruggeeft. Deze methode geeft `true` terug als het mogelijk is om de inzet te plaatsen en `false` wanneer de speler onvoldoende credits heeft om deze inzet te plaatsen.

### Spin

Maak een methode `SpinReel` met 1 parameter van het type `Random`, de methode geeft een `char` terug ('A', 'B' of 'C'). Implementeer hier de kansverdeling per rol!

> [!TIP]
> Gebruik de parameter om een willekeurig getal tot 100 te genereren: 0-49 ⇒ 'A', 50-84 ⇒ 'B', 85-99 ⇒ 'C'

### Uitbetalingsfactor

Maak een methode `PayoutMultiplier` met 3 parameters van het type `char`: `reel1`, `reel2` en `reel3`. De methode geeft:

* 10 terug als alle drie gelijk zijn aan 'A'
* 20 terug als alle drie gelijk zijn aan 'B'
* 50 terug als alle drie gelijk zijn aan 'C'
* 2 terug indien twee opeenvolgende reels dezelfde waarde hebben (bv. **AA**B, A**BB**, **CC**A, B**CC**, ...)
* 0 terug indien geen van bovenstaande

### Lets play!

Maak een methode `PlayRound` met 3 parameters: `decimal credits`, `decimal stake` en `Random rng`. Deze methode voert *één spelronde* uit en geeft het nieuwe credits-bedrag terug. 

Voorzie de volgende stappen:

* Valideer de inzet (stake) met `CanPlaceBet`. Indien `false`: toon boodschap en geef ongewijzigde `credits` terug.
* Verminder de credits met de waarde van de inzet (stake)
* Roep de `SpinReel`-methode 3 keer aan. Toon en bewaar telkens het resultaat
* Gebruik de `PayoutMultiplier` om de multiplier te bepalen
* Bereken de eventuele winst en toon deze in het consolevenster (winst = inzet x multiplier)
* Vermeerder de credits met de winst, toon deze in het consolevenster én geef deze nieuwe waarde als resultaat van de methode terug

## Programma (`Main`-methode)

* Maak de nodige variabelen aan in de `Main`-methode
* Vraag de gebruiker met hoeveel credits hij/zij wil spelen
* Zorg dat het spel gespeeld kan worden totdat de gebruiker geen credits meer over houdt
* Toon bij het begin van elke ronde de tekst `Round X, place your bets!`, waarbij `X` het aantal rondes voorstelt
* Vraag bij de start van elke ronde met welke inzet de gebruiker wil spelen
    * Stop het spel wanneer de gebruiker `'Q'` ingeeft 
    * Herhaal de vraag wanneer de gebruiker een ongeldig bedrag ingeeft 
* Gebruik de `PlayRound`-methode om een ronde te spelen, gebruik het resultaat om de nieuwe waarde van de credits te bepalen
* Toon op het einde van elke ronde de beschikbare credits

## Output

Bouw onderstaande output zo goed mogelijk na! De gebruikte tekstkleuren (buiten de standaardkleur) zijn `Magenta` en `Red`

> [!NOTE] 
> De titel speelt geen rol maar vind je helemaal onderaan indien gewenst.

> [!TIP] 
> Let op de uitlijning en formattering van de tekst!

![](images/slotmachine-output.png)

```text
 #####  #       ####### #######  #####  
#     # #       #     #    #    #     # 
#       #       #     #    #    #       
 #####  #       #     #    #     #####  
      # #       #     #    #          # 
#     # #       #     #    #    #     # 
 #####  ####### #######    #     #####
```

