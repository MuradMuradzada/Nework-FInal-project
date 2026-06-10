# Architecture Overview

## Current scope

This repository currently implements the minimum passing version of the course project:

- a WCF service exposing exchange office operations
- integration with the National Bank of Poland API
- a separate console client consuming the WCF service

## Projects

- `WCF-Service/ExchangeOffice.Contracts`
  Shared WCF contract and DTO models.
- `WCF-Service/ExchangeOffice.ServiceHost`
  Self-hosted WCF service over `BasicHttpBinding`.
- `Client-Application/ExchangeOffice.ConsoleClient`
  Simple client used to verify service communication.

## Service operations

- `Ping()`
  Returns a simple health message.
- `GetCurrentRate(string currencyCode)`
  Fetches the current NBP mid exchange rate for a given currency code.
- `ExchangeCurrency(ExchangeRequest request)`
  Converts an amount from one currency into another using NBP mid rates.

## Exchange logic

NBP table A rates are expressed as PLN per 1 unit of foreign currency.
Cross-currency exchange is calculated with PLN as the intermediary:

`convertedAmount = amount * sourceRatePln / targetRatePln`

Special handling:

- `PLN` is treated as rate `1.0`
- unsupported currency codes return a WCF fault
- invalid requests return a WCF fault

## Notes

The service is self-hosted in a console application so it can be launched easily during labs without IIS configuration. A WPF client and database layer can be added later without replacing the service contract.

The current repository is targeted to classic .NET Framework so it can be opened directly in Visual Studio and used with WCF without extra migration work.
