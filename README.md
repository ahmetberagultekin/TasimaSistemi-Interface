# Public Transport System - Interface Example (C# Windows Forms)

A C# Windows Forms application that demonstrates **interfaces**. A municipality manages different public transport vehicles (Bus, Metro) under a common contract. Every vehicle must implement `YolcuAl()` (BoardPassengers) and `UcretTahsilEt()` (CollectFare), but each vehicle does it in its own way.

## Project Structure

```
TasimaSistemi
 ├── TasimaSistemi.Lib      (Class Library)
 │    ├── ITasimaAraci.cs   -> interface
 │    ├── Otobus.cs         -> Bus, implements ITasimaAraci
 │    └── Metro.cs          -> Metro, implements ITasimaAraci
 ├── TasimaSistemi.UI       (Windows Forms App)
 │    ├── Form1.cs
 │    └── Form1.Designer.cs
 └── TasimaSistemi.UI.slnx  (Solution file)
```

## How It Works

- `ITasimaAraci` defines the common properties (`Kapasite`, `GuzergahNo`, `MevcutYolcu`) and the required methods (`YolcuAl()`, `UcretTahsilEt()`).
- A `TasimaAraci` object is never created directly. The vehicle is always either an `Otobus` or a `Metro`.
- `Otobus` (Bus) collects fares with a **card reader** and boards passengers from the front door.
- `Metro` collects fares with **turnstiles** and boards passengers at the station.
- The form holds a variable of type `ITasimaAraci` and works with both vehicle types without knowing which one it is.
- The UI is connected to the class library through a project reference (`TasimaSistemi.Lib`).

## Features

- Choose vehicle type (Bus or Metro), route number and capacity
- Create the vehicle
- Board passengers (with capacity check)
- Collect fares (Bus and Metro behave differently)
- Live occupancy status and action log

## Screenshots

![Screenshot 1](ekran1.png)
![Screenshot 2](ekran2.png)

## Requirements

- Windows
- Visual Studio 2022 (version 17.14 or later, required to open the `.slnx` solution file)
- .NET Desktop Development workload

## How to Run

1. Clone or download this repository.
2. Open the `.slnx` file in Visual Studio.
3. Make sure `TasimaSistemi.UI` is set as the startup project.
4. Press **F5** to build and run.

## Concepts Used

- Interfaces
- Interface implementation
- Polymorphism
- Class Library and project references
- Windows Forms
