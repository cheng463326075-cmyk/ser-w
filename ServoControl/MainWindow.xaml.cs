using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using ServoControl.Core;

namespace ServoControl
{
    public partial class MainWindow : Window
    {
        private ServoMotor? _motor;
        private PIDController? _pidController;
        private CommunicationService? _commService;
        private DispatcherTimer? _updateTimer;
        private bool _isRunning = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            _motor = new ServoMotor();
            _pidController = new PIDController();
            _commService = new CommunicationService();

            // 初始化串口列表
            RefreshPortList();

            // 设置更新定时器
            _updateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _updateTimer.Tick += UpdateTimer_Tick;

            // 绑定事件
            SpeedSlider.ValueChanged += (s, e) => TargetSpeedValue.Text = ((int)SpeedSlider.Value).ToString();
        }

        private void RefreshPortList()
        {
            PortComboBox.Items.Clear();
            var ports = CommunicationService.GetAvailablePorts();
            foreach (var port in ports)
            {
                PortComboBox.Items.Add(port);
            }
            if (PortComboBox.Items.Count > 0)
                PortComboBox.SelectedIndex = 0;
        }

        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            if (PortComboBox.SelectedItem == null)
            {
                MessageBox.Show("请选择串口");
                return;
            }

            string port = PortComboBox.SelectedItem.ToString()!;
            if (_commService!.Connect(port))
            {
                MessageBox.Show("连接成功");
                ConnectButton.IsEnabled = false;
                DisconnectButton.IsEnabled = true;
                StartButton.IsEnabled = true;
                PortComboBox.IsEnabled = false;
            }
            else
            {
                MessageBox.Show("连接失败");
            }
        }

        private void DisconnectButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
                StopMotor();

            _commService?.Disconnect();
            ConnectButton.IsEnabled = true;
            DisconnectButton.IsEnabled = false;
            StartButton.IsEnabled = false;
            StopButton.IsEnabled = false;
            PortComboBox.IsEnabled = true;
            MessageBox.Show("已断开连接");
        }

        private void SetSpeedButton_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TargetSpeedTextBox.Text, out double speed))
            {
                try
                {
                    _motor?.SetTargetSpeed(speed);
                    SpeedSlider.Value = speed;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"设置失败: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("请输入有效的数值");
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartMotor();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            StopMotor();
        }

        private void StartMotor()
        {
            try
            {
                _motor?.Start();
                _isRunning = true;
                _updateTimer?.Start();
                StartButton.IsEnabled = false;
                StopButton.IsEnabled = true;
                SetSpeedButton.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动失败: {ex.Message}");
            }
        }

        private void StopMotor()
        {
            _updateTimer?.Stop();
            _motor?.Stop();
            _pidController?.Reset();
            _isRunning = false;
            StartButton.IsEnabled = true;
            StopButton.IsEnabled = false;
            SetSpeedButton.IsEnabled = true;
        }

        private void UpdatePIDButton_Click(object sender, RoutedEventArgs e)
        {
            if (_pidController == null) return;

            try
            {
                if (double.TryParse(KpTextBox.Text, out double kp))
                    _pidController.Kp = kp;
                if (double.TryParse(KiTextBox.Text, out double ki))
                    _pidController.Ki = ki;
                if (double.TryParse(KdTextBox.Text, out double kd))
                    _pidController.Kd = kd;

                MessageBox.Show("PID 参数已更新");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新失败: {ex.Message}");
            }
        }

        private void UpdateTimer_Tick(object? sender, EventArgs e)
        {
            if (_motor == null || _pidController == null) return;

            // PID 计算
            double controlOutput = _pidController.Calculate(_motor.TargetSpeed, _motor.CurrentSpeed);

            // 更新电机
            _motor.Update(controlOutput);

            // 更新 UI
            StateTextBlock.Text = _motor.State.ToString();
            CurrentSpeedTextBlock.Text = $"{_motor.CurrentSpeed:F1} RPM";
            TorqueTextBlock.Text = $"{_motor.TargetTorque:F2} Nm";
            CurrentTextBlock.Text = $"{_motor.Current:F2} A";
            TemperatureTextBlock.Text = $"{_motor.Temperature:F1} °C";

            // 如果电机出错，停止运行
            if (_motor.State == ServoMotor.MotorState.Error)
            {
                StopMotor();
                MessageBox.Show("电机发生错误，已自动停止");
            }
        }
    }
}
