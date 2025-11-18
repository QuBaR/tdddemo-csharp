# Steg 3: REFACTOR - Förbättra koden

## 🔄 Detta är REFACTOR-steget i TDD-cykeln

I detta steg förbättrar vi koden medan testerna skyddar funktionaliteten.

## Vad har gjorts?

### 1. Lagt till fler tester

Nya tester som driver bättre implementation:

- `Deposit_MultipleDeposits_AccumulatesBalance` - kontrollerar att flera insättningar fungerar
- `Deposit_NegativeAmount_ThrowsException` - kontrollerar validering
- `NewAccount_HasZeroBalance` - kontrollerar initial state

### 2. Förbättrad implementation

```csharp
public void Deposit(decimal amount)
{
    if (amount <= 0)
    {
        throw new ArgumentException("Deposit amount must be positive", nameof(amount));
    }

    Balance += amount;  // Nu använder vi += istället för =
}
```

### 3. Fördelar med refaktorering

- **Säkrare**: Validering av negativa belopp
- **Korrekt**: Balance ackumuleras med +=
- **Tydligare**: Explicit konstruktor som sätter Balance = 0
- **Skyddad**: Alla tester är fortfarande gröna!

## Vad ska du göra?

### 1. Öppna projektet i Visual Studio

### 2. Bygg projektet

- Tryck `Ctrl+Shift+B`
- Ska kompilera utan fel ✅

### 3. Kör ALLA tester

- Öppna **Test Explorer** (`Ctrl+E, T`)
- Kör alla tester
- **Alla 4 tester ska vara GRÖNA!** 🟢🟢🟢🟢

### 4. Jämför med steg 2

Gå tillbaka till föregående steg och se skillnaden:
```bash
git checkout step-2-deposit-green
# Öppna BankAccount.cs och jämför
git checkout step-3-deposit-refactor
```

## 📖 TDD-lärdomar

- **Refaktorera med trygghet** - testerna garanterar att funktionalitet bevaras
- **Lägg till fler tester** - för att driva bättre implementation
- **Red-Green-Refactor** - vi har nu genomfört en komplett TDD-cykel!
- **Tester först** - även för edge cases (negativa belopp)

## 🎯 TDD-cykeln är komplett!

Du har nu sett en hel Red-Green-Refactor cykel:
1. ❌ **RED** - Skriv test som misslyckas
2. ✅ **GREEN** - Skriv minimal kod för att få testet grönt
3. 🔄 **REFACTOR** - Förbättra koden medan testerna skyddar

## Nästa steg

Gå till nästa branch för att lära dig Withdraw (uttag):
```bash
git checkout step-4-withdraw-red
```

Nu börjar vi en NY TDD-cykel för uttag-funktionalitet!
