using System;
using System.Windows.Input;
using System.Windows.Threading;
using PlmTelemetryDashboard.Models;
using PlmTelemetryDashboard.Commands;

namespace PlmTelemetryDashboard.ViewModels
{
    public class MainViewModel
    {
        public MachineTelemetry TelemetryData { get; set; }
        public ICommand ConnectCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand PowerOnCommand { get; }
        public ICommand PowerOffCommand { get; }
        public ICommand LaserOnCommand { get; }
        public ICommand LaserOffCommand { get; }
        public ICommand ServoOnCommand { get; }
        public ICommand ServoOffCommand { get; }

        private DispatcherTimer _plcSimulationTimer;
        private Random _random;

        public MainViewModel()
        {
            TelemetryData = new MachineTelemetry();
            _random = new Random();

            ConnectCommand = new RelayCommand(ExecuteConnect, CanConnect);
            DisconnectCommand = new RelayCommand(ExecuteDisconnect, CanDisconnect);
            PowerOnCommand = new RelayCommand(ExecutePowerOn, CanPowerOn);
            PowerOffCommand = new RelayCommand(ExecutePowerOff, CanPowerOff);
            LaserOnCommand = new RelayCommand(ExecuteLaserOn, CanLaserOn);
            LaserOffCommand = new RelayCommand(ExecuteLaserOff, CanLaserOff);
            ServoOnCommand = new RelayCommand(ExecuteServoOn, CanServoOn);
            ServoOffCommand = new RelayCommand(ExecuteServoOff, CanServoOff);

            // Simulate incoming TCP/IP data every 500ms
            _plcSimulationTimer = new DispatcherTimer();
            _plcSimulationTimer.Interval = TimeSpan.FromMilliseconds(500);
            _plcSimulationTimer.Tick += SimulatePlcData;
        }

        private void SimulatePlcData(object sender, EventArgs e)
        {
            // Only simulate when system is powered on and connected
            if (!TelemetryData.IsPowerOn || TelemetryData.ConnectionStatus == "Disconnected")
                return;

            // Laser intensity follows setpoint with some fluctuation
            double baseIntensity = TelemetryData.IsLaserOn ? TelemetryData.IntensitySetpoint : 0;
            double variation = _random.NextDouble() * 3 - 1.5;
            TelemetryData.TrumpfLaserIntensity = Math.Max(0, Math.Round(baseIntensity + variation, 2));

            // Temperature rises when laser is on, cools when off
            if (TelemetryData.IsLaserOn)
            {
                TelemetryData.PamWeldTemperature = Math.Round(
                    Math.Min(500, TelemetryData.PamWeldTemperature + _random.NextDouble() * 5), 2);
            }
            else
            {
                TelemetryData.PamWeldTemperature = Math.Round(
                    Math.Max(20, TelemetryData.PamWeldTemperature - _random.NextDouble() * 2), 2);
            }
        }

        private void ExecuteConnect(object obj)
        {
            TelemetryData.ConnectionStatus = "Connected - TCP/IP Active";
            _plcSimulationTimer.Start();
        }

        private bool CanConnect(object obj) => TelemetryData.ConnectionStatus == "Disconnected";

        private void ExecuteDisconnect(object obj)
        {
            TelemetryData.ConnectionStatus = "Disconnected";
            _plcSimulationTimer.Stop();
            TelemetryData.TrumpfLaserIntensity = 0;
            TelemetryData.PamWeldTemperature = 0;
            TelemetryData.IsPowerOn = false;
            TelemetryData.IsLaserOn = false;
            TelemetryData.IsServoOn = false;
        }

        private bool CanDisconnect(object obj) => TelemetryData.ConnectionStatus != "Disconnected";

        private void ExecutePowerOn(object obj)
        {
            if (TelemetryData.ConnectionStatus == "Disconnected")
                return;
            TelemetryData.IsPowerOn = true;
        }

        private bool CanPowerOn(object obj) => !TelemetryData.IsPowerOn && TelemetryData.ConnectionStatus != "Disconnected";

        private void ExecutePowerOff(object obj)
        {
            TelemetryData.IsPowerOn = false;
            TelemetryData.IsLaserOn = false;
            TelemetryData.IsServoOn = false;
        }

        private bool CanPowerOff(object obj) => TelemetryData.IsPowerOn;

        private void ExecuteLaserOn(object obj)
        {
            if (!TelemetryData.IsPowerOn)
                return;
            TelemetryData.IsLaserOn = true;
        }

        private bool CanLaserOn(object obj) => TelemetryData.IsPowerOn && !TelemetryData.IsLaserOn;

        private void ExecuteLaserOff(object obj)
        {
            TelemetryData.IsLaserOn = false;
        }

        private bool CanLaserOff(object obj) => TelemetryData.IsLaserOn;

        private void ExecuteServoOn(object obj)
        {
            if (!TelemetryData.IsPowerOn)
                return;
            TelemetryData.IsServoOn = true;
        }

        private bool CanServoOn(object obj) => TelemetryData.IsPowerOn && !TelemetryData.IsServoOn;

        private void ExecuteServoOff(object obj)
        {
            TelemetryData.IsServoOn = false;
        }

        private bool CanServoOff(object obj) => TelemetryData.IsServoOn;
    }
}
