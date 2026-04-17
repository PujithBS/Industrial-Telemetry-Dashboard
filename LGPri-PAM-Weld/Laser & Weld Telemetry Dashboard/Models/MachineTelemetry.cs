using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PlmTelemetryDashboard.Models
{
    public class MachineTelemetry : INotifyPropertyChanged
    {
        private double _trumpfLaserIntensity;
        private double _pamWeldTemperature;
        private string _connectionStatus = "Disconnected";
        private bool _isPowerOn;
        private bool _isLaserOn;
        private bool _isServoOn;
        private double _intensitySetpoint = 50;

        public double TrumpfLaserIntensity
        {
            get => _trumpfLaserIntensity;
            set { _trumpfLaserIntensity = value; OnPropertyChanged(); }
        }

        public double PamWeldTemperature
        {
            get => _pamWeldTemperature;
            set { _pamWeldTemperature = value; OnPropertyChanged(); }
        }

        public string ConnectionStatus
        {
            get => _connectionStatus;
            set { _connectionStatus = value; OnPropertyChanged(); }
        }

        public bool IsPowerOn
        {
            get => _isPowerOn;
            set { _isPowerOn = value; OnPropertyChanged(); }
        }

        public bool IsLaserOn
        {
            get => _isLaserOn;
            set { _isLaserOn = value; OnPropertyChanged(); }
        }

        public bool IsServoOn
        {
            get => _isServoOn;
            set { _isServoOn = value; OnPropertyChanged(); }
        }

        public double IntensitySetpoint
        {
            get => _intensitySetpoint;
            set { _intensitySetpoint = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
