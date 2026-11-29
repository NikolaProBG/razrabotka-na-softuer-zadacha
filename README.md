# Калкулатор (Windows Forms)

Учебна задача по предмета „Разработка на софтуер“: калкулатор на C#, чийто интерфейс е създаден изцяло с код, без визуалния дизайнер на Visual Studio.

## Какво прави

- Събиране, изваждане, умножение и деление на две числа.
- Показва целия израз над резултата (например `12 + 3 =`).
- Бутон `C` за изчистване.
- Проверка за деление на нула.

## Стартиране

Нужни са Windows и .NET 8 SDK (или Visual Studio с работна среда „.NET desktop development“).

1. Отворете `calculatorOriginal/calculatorOriginal.sln` във Visual Studio и натиснете F5, или
2. от команден ред: `dotnet run --project calculatorOriginal/calculatorOriginal`

## За кода

Целият код е в `calculatorOriginal/calculatorOriginal/Program.cs`. Към всеки ред има обяснителен коментар за това как се създават и подреждат контролите (`Form`, `Button`, `TextBox`, `Label`) и как се обработват събитията им.
