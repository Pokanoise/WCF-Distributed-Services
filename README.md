# WCF Distributed Services

Build the services first, then build your own browser that uses them. This repo is the result: two WCF services in C#, a Windows Forms browser that consumes them, and a web page that reuses the same services from the browser.

**Live demo:** [Comfy Browser Demos](https://pokanoise.github.io/WCF-Distributed-Services/) - the static weather and calculator pages from the desktop app. The full system runs in Visual Studio.

## How it fits together

- Two services hold the logic
  - Temperature conversion, Fahrenheit to Celsius and back
  - Number sorting, takes a list and returns it sorted
- Two clients use the same services
  - A desktop browser app built in Windows Forms
  - A web page built with ASP.NET Web Forms
- Neither client does the math itself. Both call the services, which is the point of the design.

## The services

### Temperature-Conversion-Service

A WCF service with two operations:

- `f2c` converts Fahrenheit to Celsius
- `c2f` converts Celsius to Fahrenheit

### Sorting-Service

A WCF service with one operation:

- `sort` takes a comma-separated list of numbers and returns them in sorted order

## The clients

### Comfy-Browser

A Windows Forms browser built from scratch:

- Address bar with back, forward, refresh, and home
- A weather app as the home page, with city search and a Celsius and Fahrenheit toggle
- A calculator page bundled in
- Buttons that open the temperature conversion and sorting windows, which call the services above

### Web-Client

An ASP.NET Web Forms page with the same temperature conversion and sorting features, calling the same two services. Same logic, different front end.

## Running it

This is a Visual Studio solution on .NET Framework 4.7.2.

1. Open `WCF-Distributed-Services.sln` in Visual Studio.
2. Start the two services first, Temperature-Conversion-Service and Sorting-Service, so the clients have something to call.
3. Run Comfy-Browser or Web-Client.

The weather app needs a free OpenWeatherMap API key. The first time it runs, it asks you to paste your own key and remembers it in your browser. No key is stored in this repo.

## Tech

- C# and .NET Framework 4.7.2
- WCF services with generated client proxies
- Windows Forms
- ASP.NET Web Forms
- HTML, CSS, and JavaScript for the bundled weather and calculator pages
- OpenWeatherMap API for weather data
