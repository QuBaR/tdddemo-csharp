# Steg 9: FINAL - Komplett BankAccount

## ✅ Den kompletta lösningen

Detta är den slutliga, fullständiga implementationen av BankAccount-klassen utvecklad med TDD.

## 📊 Sammanfattning

### Funktionalitet

✅ **Deposit (Insättning)**
- Sätt in pengar på kontot
- Validerar att belopp är positivt
- Ackumulerar balans korrekt

✅ **Withdraw (Uttag)**
- Ta ut pengar från kontot
- Validerar att belopp är positivt
- Kontrollerar insufficient funds
- Minskar balans korrekt

✅ **Balance (Saldo)**
- Börjar på 0 för nya konton
- Uppdateras korrekt vid transaktioner
- Read-only från utsidan (private set)

### Test Coverage

**8 tester** som täcker:
- ✅ Basic deposit
- ✅ Multiple deposits
- ✅ Negative deposit (throws)
- ✅ New account has zero balance
- ✅ Valid withdrawal
- ✅ Insufficient funds (throws)
- ✅ Negative withdrawal (throws)
- ✅ Zero withdrawal (throws)

## 🎯 TDD-resa

Denna lösning byggdes genom **sex steg** med två kompletta TDD-cykler:

### Cykel 1: Deposit (Steg 1-3)
1. **RED** - Skrev test för Deposit, kompilerade inte
2. **GREEN** - Simpel implementation (Balance = amount)
3. **REFACTOR** - Korrekt implementation (Balance += amount) + validering

### Cykel 2: Withdraw (Steg 4-6)
4. **RED** - Skrev tester för Withdraw, kompilerade inte
5. **GREEN** - Enkel implementation, tester gröna
6. **REFACTOR** - Lagt till validering för edge cases

## 📖 Vad vi lärt oss

### TDD-principer

1. **Test First** - Skriv alltid testet innan koden
2. **Red-Green-Refactor** - Följ cykeln strikt
3. **Minimal kod** - Skriv bara vad testerna kräver
4. **Refaktorera med trygghet** - Testerna skyddar funktionalitet
5. **Ett steg i taget** - Lägg till en feature åt gången

### Kodkvalitet

- **SOLID principer**: Varje metod har ett ansvar
- **Tydlig felhantering**: ArgumentException vs InvalidOperationException
- **Inkapsling**: Balance är read-only utifrån
- **Validering**: Edge cases hanteras korrekt

## 💻 Vad ska du göra?

### 1. Kör alla tester

```bash
dotnet test
```

Alla 8 tester ska vara gröna!

### 2. Experimentera

Lägg till nya features med TDD:
- **Transfer** mellan konton
- **Transaction history**
- **Account owner** (namn, ID)
- **Interest calculation**

För varje ny feature:
1. Skriv test först (RED)
2. Minimal implementation (GREEN)
3. Förbättra och validera (REFACTOR)

### 3. Utmaning: Lägg till GetTransactionHistory()

Försök själv att lägga till en funktion som returnerar alla transaktioner.
Använd TDD:
```csharp
[Fact]
public void GetTransactionHistory_AfterDepositAndWithdraw_ReturnsAllTransactions()
{
    // Skriv testet först!
}
```

## 🔍 Reflektionsfrågor

1. **Varför ska vi skriva tester FÖRST?**
   - Säkerställer att vi tänker på användningen före implementationen
   - Garanterar att koden är testbar
   - Förhindrar att vi skriver onödig kod

2. **Vad händer om vi skippar RED-fasen?**
   - Vi vet inte säkert att testet faktiskt testar något
   - Risk för "false positive" tester

3. **Varför minimal kod i GREEN-fasen?**
   - Tvingar oss att skriva bättre tester
   - Förhindrar over-engineering
   - Snabbare feedback-loop

## 🎓 Nästa steg i TDD-resan

- **Mocking**: Lär dig mocka externa dependencies
- **Integration tests**: Testa flera komponenter tillsammans
- **Test patterns**: Arrange-Act-Assert, Given-When-Then
- **Code coverage**: Använd verktyg som Coverlet

## 📚 Resurser

- [xUnit Documentation](https://xunit.net/)
- [TDD by Example - Kent Beck](https://www.amazon.com/Test-Driven-Development-Kent-Beck/dp/0321146530)
- [Microsoft Testing Docs](https://learn.microsoft.com/en-us/dotnet/core/testing/)

---

**Grattis! Du har genomfört en komplett TDD-övning! 🎉**
