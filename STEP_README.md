# Steg 4: RED - Test för Withdraw

## 🔴 Tillbaka till RÖDA steget - Ny TDD-cykel

Vi börjar en NY Red-Green-Refactor cykel för uttag-funktionalitet (Withdraw).

## Vad har gjorts?

1. Lagt till två nya tester:
   - `Withdraw_ValidAmount_DecreasesBalance` - kontrollerar att uttag minskar balansen
   - `Withdraw_InsufficientFunds_ThrowsException` - kontrollerar att uttag över saldo kastar exception

2. Koden från steg 3 finns kvar (Deposit fungerar fortfarande)

## ⚠️ Problemet

**Koden kompilerar INTE!**

`Withdraw()` metoden finns inte än, så testerna kan inte kompileras.

## Vad ska du göra?

### 1. Öppna projektet i Visual Studio

### 2. Bygg projektet

- Tryck `Ctrl+Shift+B`

### 3. Se felen

Du ska se kompileringsfel:
```
Error CS1061: 'BankAccount' does not contain a definition for 'Withdraw'
```

### 4. Reflektera över testerna

Innan du går vidare, läs testerna noggrant:

```csharp
[Fact]
public void Withdraw_ValidAmount_DecreasesBalance()
{
    var account = new BankAccount();
    account.Deposit(100m);
    account.Withdraw(30m);
    Assert.Equal(70m, account.Balance);
}
```

Vad säger testet om hur Withdraw ska fungera?
- Ta emot ett belopp som parameter
- Minska balansen med det beloppet
- Kasta exception om saldo är för lågt

## 📖 TDD-lärdomar

- **En feature i taget** - vi lägger till Withdraw-funktionalitet steg för steg
- **Testa edge cases direkt** - vi testar både lyckade uttag och fel (insufficient funds)
- **Bygg på befintlig kod** - Deposit-funktionalitet är kvar och fungerar

## 🔄 Vi är i RED-fasen igen

Detta är början på en ny TDD-cykel:
1. ❌ **RED** ← Vi är här! Testet kompilerar inte
2. ✅ GREEN - Kommer härnäst
3. 🔄 REFACTOR - Sedan förbättring

## Nästa steg

Gå till nästa branch för att implementera Withdraw:
```bash
git checkout step-5-withdraw-green
```
