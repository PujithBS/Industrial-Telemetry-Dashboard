# PLM Telemetry Dashboard

A professional-grade Laser & Weld Telemetry Dashboard built with **WPF (Windows Presentation Foundation)** and **strict MVVM (Model-View-ViewModel)** architecture.

## Project Overview

This application demonstrates enterprise-level C# development by monitoring real-time sensor data from:

- **TRUMPF Lasers** - High-precision laser intensity monitoring
- **PAM WELD** - Advanced welding temperature telemetry
- **TCP/IP PLC Communication** - Simulated industrial automation data stream

## Architecture

The project follows **MVVM** architectural pattern to separate concerns and enable testability:

```
PlmTelemetryDashboard/
├── Commands/              # Infrastructure for command binding
│   └── RelayCommand.cs    # ICommand implementation for button binding
├── Models/                # Data structures
│   └── MachineTelemetry.cs # Observable telemetry data with INotifyPropertyChanged
├── ViewModels/            # Business logic & state management
│   └── MainViewModel.cs    # Connects View to Model, handles PLC simulation
├── App.xaml               # Application entry point
├── App.xaml.cs
├── MainWindow.xaml        # WPF UI with data bindings
├── MainWindow.xaml.cs
└── PlmTelemetryDashboard.csproj
```

## Project Structure

### Commands/RelayCommand.cs

- Implements `ICommand` interface
- Enables MVVM-style command binding for button clicks
- Supports execute/can-execute predicates
- Uses `CommandManager.RequerySuggested` for dynamic button state updates

### Models/MachineTelemetry.cs

- Implements `INotifyPropertyChanged` for data binding
- Exposes properties:
  - `TrumpfLaserIntensity` (0-100%)
  - `PamWeldTemperature` (0-500°C)
  - `ConnectionStatus` (Connected/Disconnected)

### ViewModels/MainViewModel.cs

- **ConnectCommand**: Initiates TCP/IP simulation with `DispatcherTimer`
- **DisconnectCommand**: Stops simulation and resets sensors
- **SimulatePlcData**: Generates realistic fluctuating sensor data every 500ms
- Demonstrates business logic separation from UI

### Views (MainWindow.xaml)

- **Data Binding**: All UI elements bound to ViewModel properties via `{Binding}`
- **ProgressBars**: Real-time laser intensity and temperature visualization
- **Status Display**: Network connection status with color coding
- **Dark Theme**: Professional dark UI (#1e1e1e) with accent colors

## How to Open & Build

### Option 1: Visual Studio (Recommended)

1. Open **Visual Studio 2022** or later
2. File → Open → Folder
3. Navigate to `PlmTelemetryDashboard` folder
4. Visual Studio will auto-detect the `.csproj` file
5. Press **Ctrl+Shift+B** to build
6. Press **F5** to run

### Option 2: Visual Studio Code

1. Open the folder in VS Code
2. Install C# Dev Kit extension (Microsoft)
3. Terminal → New Terminal
4. Run: `dotnet build`
5. Run: `dotnet run`

### Option 3: Command Line

```powershell
cd "Laser & Weld Telemetry Dashboard"
dotnet build
dotnet run
```

## Key Features

✅ **MVVM Architecture** - Enterprise-grade separation of concerns  
✅ **Data Binding** - Real-time UI updates from model changes  
✅ **Command Binding** - Buttons connected to ViewModel commands  
✅ **PLC Simulation** - Realistic industrial sensor data generation  
✅ **TCP/IP Status** - Network connection state management  
✅ **Professional UI** - Dark theme with progress visualization  
✅ **.NET 8** - Modern C# with latest language features

## Technical Stack

- **Framework**: .NET 8.0 (Windows)
- **UI**: WPF (Windows Presentation Foundation)
- **Architecture**: MVVM
- **Language**: C# 12
- **Build System**: MSBuild via .csproj

## Design Patterns Implemented

| Pattern                    | Location         | Purpose                                 |
| -------------------------- | ---------------- | --------------------------------------- |
| **MVVM**                   | Entire app       | Separates UI from business logic        |
| **ICommand**               | RelayCommand     | Binds user actions to ViewModel methods |
| **INotifyPropertyChanged** | MachineTelemetry | Notifies UI of data changes             |
| **Dependency Injection**   | MainWindow.xaml  | Injects MainViewModel into XAML         |

## How to Extend

### Add a New Sensor

1. Add property to `MachineTelemetry.cs`:

```csharp
private double _newSensorValue;
public double NewSensorValue
{
    get => _newSensorValue;
    set { _newSensorValue = value; OnPropertyChanged(); }
}
```

2. Update `SimulatePlcData()` in `MainViewModel.cs`:

```csharp
TelemetryData.NewSensorValue = _random.NextDouble() * 100;
```

3. Add UI binding in `MainWindow.xaml`:

```xml
<StackPanel>
    <TextBlock Text="Sensor Name"/>
    <ProgressBar Value="{Binding TelemetryData.NewSensorValue}" Maximum="100"/>
</StackPanel>
```

### Real TCP/IP Integration

Replace `SimulatePlcData()` with actual socket communication:

```csharp
using System.Net.Sockets;

// Connect to real PLC
TcpClient client = new TcpClient("192.168.1.100", 502);
NetworkStream stream = client.GetStream();
// Parse incoming data and update TelemetryData properties
```

## Interview Talking Points

When showing this to hiring managers:

1. **"This demonstrates MVVM"** - Point out how ViewModel is completely separate from UI, making it testable
2. **"Real machine knowledge"** - Variable names (TRUMPF, PAM WELD) prove you understand hardware
3. **"Enterprise patterns"** - RelayCommand, INotifyPropertyChanged, binding architecture
4. **"Scalable design"** - New sensors can be added without touching existing code
5. **"Production-ready"** - Async-capable (DispatcherTimer), proper namespace organization
6. **"Modern .NET"** - Built on .NET 8, not legacy Framework

## Git Integration

Included `.gitignore` prevents committing:

- `bin/` and `obj/` directories
- `.vs/` cache
- `*.user` files
- NuGet packages

```bash
git init
git add .
git commit -m "Initial MVVM telemetry dashboard"
```

## Next Steps

- Add real TCP/IP socket communication
- Implement data logging to CSV/database
- Add charts/graphing with LiveCharts or OxyPlot
- Create alarm thresholds and notifications
- Add configuration file support

---

**Built to impress in interviews and deployable to production.** 🚀
