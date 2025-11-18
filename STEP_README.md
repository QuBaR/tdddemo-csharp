# Steg 1: RED - Skriv testet först

## 🔴 Detta är det RÖDA steget i TDD-cykeln

I detta steg skriver vi **endast testet** - ingen implementation finns än!

## Vad har gjorts?

1. Skapat `BankAccountTests.cs` med ett test för `Deposit()` metoden
2. Testet förväntar sig:
   - En klass `BankAccount`
   - En metod `Deposit(decimal amount)`
   - En property `Balance`

## ⚠️ Problemet

**Koden kompilerar INTE!** Detta är förväntat i TDD.

## Vad ska du göra?

### 1. Öppna projektet i Visual Studio

Öppna `TDDDemo.sln`

### 2. Bygg projektet

- Tryck `Ctrl+Shift+B` eller välj **Build → Build Solution**

### 3. Se felen

Du ska se kompileringsfel som:
```
Error CS0246: The type or namespace name 'BankAccount' could not be found
```

Detta är **perfekt**! I TDD skriver vi testet först, så det är förväntat att det inte fungerar.

### 4. Försök köra testet

- Öppna **Test Explorer** (View → Test Explorer eller `Ctrl+E, T`)
- Testet kommer inte att visas eftersom koden inte kompilerar

## 📖 TDD-lärdomar

- **Skriv testet FÖRST** - innan någon produktionskod existerar
- **Se felet** - bekräfta att testet fångar vad som ska implementeras
- **Röd stapel är bra** - det betyder att testet faktiskt kontrollerar något

## Nästa steg

Gå till nästa branch:
```bash
git checkout step-2-deposit-green
```

I nästa steg kommer vi att skriva **minsta möjliga kod** för att få testet grönt.
