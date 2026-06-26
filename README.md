# FX Exchange App

C# solution for the FX Exchange programming exercise.

The main solution is `FXExchangeConsoleApp`, because the assignment asks for a command-line tool. I also created Web API solution for more of a real life scenario - `FXExchangeWebApp`

## Run the Console App

From the solution folder:

```powershell
dotnet run --project .\FXExchangeConsoleApp\FXExchangeConsoleApp.csproj -- EUR/DKK 1
```

Command format:

```text
Exchange <currency pair> <amount to exchange>
```

Examples:

```powershell
dotnet run --project .\FXExchangeConsoleApp\FXExchangeConsoleApp.csproj -- EUR/DKK 1
dotnet run --project .\FXExchangeConsoleApp\FXExchangeConsoleApp.csproj -- DKK/EUR 743.94
dotnet run --project .\FXExchangeConsoleApp\FXExchangeConsoleApp.csproj -- EUR/USD 100
```

## Run Tests

```powershell
dotnet test
```

## Optional Web API

Run the Web API:

```powershell
dotnet run --project .\FXExchangeWebApp\FXExchangeWebApp.csproj
```

Swagger:

```text
http://localhost:5003/swagger
```

Example request:

```text
GET /v1/CurrencyExchange?currencyFrom=EUR&currencyTo=DKK&amount=1
```

The Web API uses free external API called Frankfurter for live exchange rates. The console app uses the hardcoded rates from the assignment.
