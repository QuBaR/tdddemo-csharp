# Steg 6: REFACTOR - Förbättra Withdraw

## 🔄 REFACTOR-steget för Withdraw

Vi förbättrar Withdraw-implementationen med validering och fler tester.

## Vad har gjorts?

### 1. Lagt till nya tester

- `Withdraw_NegativeAmount_ThrowsException` - validerar att negativa belopp inte tillåts
- `Withdraw_ZeroAmount_ThrowsException` - validerar att noll-belopp inte tillåts

### 2. Förbättrad Withdraw-metod

```csharp
public void Withdraw(decimal amount)
{
    if (amount <= 0)
    {
        throw new ArgumentException("Withdrawal amount must be positive", nameof(amount));
    }

    if (amount > Balance)
    {
        throw new InvalidOperationException("Insufficient funds");
    }

    Balance -= amount;
}
```

## 💡 Förbättringar

- **Validering först**: Kollar om amount är positivt INNAN vi kollar saldo
- **Konsekvent med Deposit**: Båda metoderna validerar nu negativa belopp
- **Tydliga felmeddelanden**: Olika exceptions för olika feltyper
  - `ArgumentException` för ogiltiga argument (negativa/noll belopp)
  - `InvalidOperationException` för otillåtna operationer (insufficient funds)

## Vad ska du göra?

### 1. Öppna projektet i Visual Studio

### 2. Bygg projektet

- Tryck `Ctrl+Shift+B`
- Kompilerar utan fel ✅

### 3. Kör ALLA tester

- Öppna **Test Explorer** (`Ctrl+E, T`)
- Kör alla tester
- **Alla 8 tester ska vara GRÖNA!** 🟢×8

### 4. Jämför med steg 5

Öppna båda versionerna och se skillnaden:
```bash
# I en annan terminal/kommandotolk
git show step-5-withdraw-green:BankAccount/BankAccount.cs
git show step-6-withdraw-refactor:BankAccount/BankAccount.cs
```

## 📖 TDD-lärdomar

- **Refaktorera i små steg** - vi lade till tester och implementation tillsammans
- **Tester ger trygghet** - vi kan ändra koden utan att bryta funktionalitet
- **Edge cases är viktiga** - negativa belopp, noll, insufficient funds
- **Konsistens** - Deposit och Withdraw validerar på samma sätt

## 🎯 Andra TDD-cykeln komplett!

Vi har nu genomfört två kompletta Red-Green-Refactor cykler:
1. **Deposit-funktionalitet** (Steg 1-3)
2. **Withdraw-funktionalitet** (Steg 4-6)

## Nästa steg

Nu har vi en fungerande BankAccount med grundläggande funktionalitet.
I nästa steg ska vi titta på mer avancerade scenarier.

```bash
git checkout step-7-validation-red
```

Eller gå till final branch för den kompletta lösningen:
```bash
git checkout step-9-final
```
