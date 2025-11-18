# Steg 5: GREEN - Implementation av Withdraw

## 🟢 GRÖNA steget för Withdraw

Vi har implementerat `Withdraw()` metoden för att få testerna gröna.

## Vad har gjorts?

Lagt till `Withdraw()` metod i BankAccount:

```csharp
public void Withdraw(decimal amount)
{
    if (amount > Balance)
    {
        throw new InvalidOperationException("Insufficient funds");
    }

    Balance -= amount;
}
```

## 💡 Implementation

Koden är enkel men funktionell:
- Kontrollerar att det finns tillräckligt med pengar på kontot
- Kastar `InvalidOperationException` om saldo är för lågt
- Minskar balansen med uttaget belopp

Notera att vi INTE kontrollerar om `amount` är negativt eller noll ännu.
Våra tester kräver inte det, så vi implementerar det inte (TDD-principen!).

## Vad ska du göra?

### 1. Öppna projektet i Visual Studio

### 2. Bygg projektet

- Tryck `Ctrl+Shift+B`
- **Nu ska det kompilera!** ✅

### 3. Kör ALLA tester

- Öppna **Test Explorer** (`Ctrl+E, T`)
- Kör alla tester
- **Alla 6 tester ska vara GRÖNA!** 🟢🟢🟢🟢🟢🟢

### 4. Experimentera

Testa att köra enskilda tester:
- Högerklicka på `Withdraw_ValidAmount_DecreasesBalance` → Run
- Högerklicka på `Withdraw_InsufficientFunds_ThrowsException` → Run

### 5. Fundera över edge cases

Vad händer om vi anropar:
```csharp
account.Withdraw(-50m);  // Negativt belopp?
account.Withdraw(0m);     // Noll?
```

Testerna kontrollerar inte detta, så vi har inte implementerat validering för det.
I nästa steg (refactor) kan vi lägga till detta!

## 📖 TDD-lärdomar

- **Implementera bara vad testerna kräver** - vi validerar inte negativa belopp än
- **Testerna driver designen** - vi valde `InvalidOperationException` baserat på testet
- **Grön stapel = klart** - när alla tester är gröna kan vi stoppa eller refaktorera

## 🔄 TDD-cykel status

1. ❌ RED - Testet fanns men kompilerade inte
2. ✅ **GREEN** ← Vi är här! Testerna är gröna
3. 🔄 REFACTOR - Nästa steg

## Nästa steg

Gå till nästa branch för refaktorering:
```bash
git checkout step-6-withdraw-refactor
```
