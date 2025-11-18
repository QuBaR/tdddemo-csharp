# TDD Demo - BankAccount

En steg-för-steg demonstration av Test-Driven Development (TDD) i C# med xUnit.

## Beskrivning

Detta projekt visar TDD-processen genom att bygga en `BankAccount` klass. Varje git branch representerar ett steg i TDD-cykeln: **Red → Green → Refactor**.

## Struktur

- **BankAccount** - Huvudprojektet (class library)
- **BankAccount.Tests** - Test-projektet (xUnit)

## TDD-Cykel: Branches

### Feature 1: Deposit (Insättning)

1. **`step-1-deposit-red`** - Skriv testet först (RÖTT)
   - Endast test för `Deposit()` metoden
   - Ingen implementation
   - Testet misslyckas (röd stapel i Visual Studio)

2. **`step-2-deposit-green`** - Minimal kod (GRÖNT)
   - Enklaste möjliga implementation
   - Testet lyckas (grön stapel)

3. **`step-3-deposit-refactor`** - Förbättra koden (REFACTOR)
   - Renare kod, validering
   - Testerna skyddar funktionaliteten

### Feature 2: Withdraw (Uttag)

4. **`step-4-withdraw-red`** - Test för uttag (RÖTT)
5. **`step-5-withdraw-green`** - Implementation (GRÖNT)
6. **`step-6-withdraw-refactor`** - Refaktorering (REFACTOR)

### Feature 3: Validering

7. **`step-7-validation-red`** - Tester för edge cases (RÖTT)
8. **`step-8-validation-green`** - Implementation (GRÖNT)
9. **`step-9-final`** - Komplett lösning

## Hur man använder demon

### För studenter:

1. Klona detta repository
2. Checka ut varje branch i ordning:
   ```bash
   git checkout step-1-deposit-red
   ```
3. Öppna lösningen i Visual Studio
4. Följ instruktionerna i varje branch

### För lärare:

Se `INSTRUCTIONS.md` för pedagogiska tips och genomgångsförslag.

## Kör tester

I Visual Studio:
- **Test Explorer**: View → Test Explorer (Ctrl+E, T)
- **Kör alla tester**: Högerklicka → Run All
- **Kör enskilt test**: Högerklicka på testet → Run

Från kommandoraden:
```bash
dotnet test
```

## Krav

- .NET SDK (version 6.0 eller senare)
- Visual Studio 2022 (Community Edition eller senare)
  - Eller Visual Studio Code med C# extension

## Viktiga TDD-principer

1. **Skriv testet FÖRST** - innan någon kod existerar
2. **Se testet misslyckas** - bekräfta att testet fångar det som ska implementeras
3. **Skriv minimal kod** - bara tillräckligt för att få testet grönt
4. **Refaktorera** - förbättra koden medan testerna ger trygghet

---

**Lycka till med TDD! 🚀**
