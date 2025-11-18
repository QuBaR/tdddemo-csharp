# Steg 2: GREEN - Skriv minimal kod

## 🟢 Detta är det GRÖNA steget i TDD-cykeln

I detta steg skriver vi **minsta möjliga kod** för att få testet att bli grönt.

## Vad har gjorts?

1. Skapat `BankAccount.cs` med:
   - `Balance` property
   - `Deposit()` metod

2. Implementationen är **extremt enkel**:
   ```csharp
   public void Deposit(decimal amount)
   {
       Balance = amount;
   }
   ```

## 💡 Varför så enkel kod?

I TDD skriver vi **bara tillräckligt för att få testet grönt**.

Notera att `Deposit` metoden sätter `Balance = amount` istället för `Balance += amount`.
Detta verkar fel, men det är faktiskt **rätt i TDD**!

Vårt enda test kollar bara om balansen är 100 efter en insättning på 100.
Den kontrollerar INTE vad som händer vid flera insättningar.

## Vad ska du göra?

### 1. Öppna projektet i Visual Studio

Öppna `TDDDemo.sln`

### 2. Bygg projektet

- Tryck `Ctrl+Shift+B`
- **Nu ska det kompilera utan fel!** ✅

### 3. Kör testet

- Öppna **Test Explorer** (`Ctrl+E, T`)
- Kör testet `Deposit_PositiveAmount_IncreasesBalance`
- **Testet ska bli GRÖNT!** 🟢

### 4. Reflektera

- Implementationen verkar för enkel - men det är poängen!
- Vi har skrivit exakt tillräckligt kod för att uppfylla testet
- Om vi vill ha bättre funktionalitet måste vi skriva fler tester

## 📖 TDD-lärdomar

- **Minsta möjliga kod** - skriv inte mer än vad testerna kräver
- **Grön stapel är målet** - när testet är grönt, sluta koda
- **Tester driver designen** - om implementation är för enkel, lägg till fler tester

## Nästa steg

Gå till nästa branch:
```bash
git checkout step-3-deposit-refactor
```

I nästa steg kommer vi att **refaktorera** koden för att göra den bättre.
