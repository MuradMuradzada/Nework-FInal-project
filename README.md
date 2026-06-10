# Network Application Development

## Project title

Currency Exchange Office Service

## Author

- Name: `Muradzada Murad`
- Student ID: `73529`

## Project description

This project implements a WCF-based currency exchange office service for the Network Application Development course.  
The current version includes:

- a WCF service exposing exchange operations
- current exchange rate retrieval from the National Bank of Poland API
- a separate console client consuming the service

## Repository structure

```text
/WCF-Service
  /ExchangeOffice.Contracts
  /ExchangeOffice.ServiceHost
/Client-Application
  /ExchangeOffice.ConsoleClient
/Database
/Documentation
README.md
```

## Technologies

- .NET Framework 4.x
- WCF
- Visual Studio
- National Bank of Poland API: http://api.nbp.pl/en.html

## Implemented functionality

- retrieving the current exchange rate for a selected currency code
- exchanging one currency into another using NBP mid rates
- consuming the service from a separate client application

## How to run

1. Open `NetworkApplicationDevelopment.sln` in Visual Studio.
2. Build the solution.
3. Set `ExchangeOffice.ServiceHost` as the startup project and run it.
4. In a second Visual Studio instance, or after the host is running, start `ExchangeOffice.ConsoleClient`.
5. The client will call the service and print sample exchange data.

The sample configuration uses `http://localhost:5357/ExchangeOfficeService`.

## Troubleshooting

If the service host reports `AddressAccessDeniedException`, start Visual Studio as Administrator or reserve the HTTP URL namespace once from an elevated terminal:

```powershell
netsh http add urlacl url=http://localhost:5357/ExchangeOfficeService/ user="YOUR-PC-NAME\YOUR-USER"
```

This is a Windows requirement for self-hosted WCF services over HTTP.

## Notes for further labs

- Add a WPF client in `Client-Application`.
- Add database scripts in `Database`.
- Extend the service with user accounts, balances, and transaction history.
