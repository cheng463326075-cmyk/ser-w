using System;

namespace ServoControl.Core
{
    /// <summary>
    /// 伺服电机模型
    /// </summary>
    public class ServoMotor
    {
        public enum MotorState
        {
            Stopped,
            Running,
            Error
        }

        private MotorState _state = MotorState.Stopped;
        private double _currentSpeed = 0;        // 当前速度 (RPM)
        private double _targetSpeed = 0;        // 目标速度 (RPM)
        private double _targetTorque = 0;       // 目标转矩 (Nm)
        private double _temperature = 25;       // 电机温度 (°C)
        private double _current = 0;            // 电机电流 (A)

        public MotorState State => _state;
        public double CurrentSpeed => _currentSpeed;
        public double TargetSpeed => _targetSpeed;
        public double TargetTorque => _targetTorque;
        public double Temperature => _temperature;
        public double Current => _current;

        public const double MaxSpeed = 3000;       // 最大速度 RPM
        public const double MaxTorque = 50;        // 最大转矩 Nm
        public const double MaxCurrent = 20;       // 最大电流 A
        public const double MaxTemperature = 80;   // 最大温度 °C

        /// <summary>
        /// 启动电机
        /// </summary>
        public void Start()
        {
            if (_state == MotorState.Error)
                throw new InvalidOperationException("电机处于错误状态，无法启动");

            _state = MotorState.Running;
        }

        /// <summary>
        /// 停止电机
        /// </summary>
        public void Stop()
        {
            _state = MotorState.Stopped;
            _currentSpeed = 0;
            _targetTorque = 0;
            _current = 0;
        }

        /// <summary>
        /// 设置目标速度
        /// </summary>
        public void SetTargetSpeed(double speed)
        {
            if (speed < 0 || speed > MaxSpeed)
                throw new ArgumentOutOfRangeException(nameof(speed), $"速度必须在 0 到 {MaxSpeed} RPM 之间");

            _targetSpeed = speed;
        }

        /// <summary>
        /// 更新电机状态（模拟电机动态）
        /// </summary>
        public void Update(double controlOutput)
        {
            if (_state != MotorState.Running)
                return;

            // 模拟电机一阶系统响应
            double tau = 0.1; // 时间常数
            double dt = 0.01; // 采样时间
            _currentSpeed += (controlOutput - _currentSpeed) * (dt / (tau + dt));

            // 限制速度
            if (_currentSpeed > MaxSpeed) _currentSpeed = MaxSpeed;
            if (_currentSpeed < 0) _currentSpeed = 0;

            // 模拟转矩和电流
            _targetTorque = controlOutput * MaxTorque / 100;
            _current = Math.Abs(controlOutput) * MaxCurrent / 100;

            // 模拟温度上升
            double heatingRate = _current * _current * 0.001; // 焦耳热
            double coolingRate = (_temperature - 25) * 0.01;   // 散热
            _temperature += (heatingRate - coolingRate) * dt;

            // 过温保护
            if (_temperature > MaxTemperature)
            {
                _state = MotorState.Error;
                Stop();
            }
        }

        /// <summary>
        /// 清除错误状态
        /// </summary>
        public void ClearError()
        {
            _state = MotorState.Stopped;
            _temperature = 25;
        }
    }
}
