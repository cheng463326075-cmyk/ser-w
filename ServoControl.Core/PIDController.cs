using System;

namespace ServoControl.Core
{
    /// <summary>
    /// PID 控制器 - 用于伺服电机恒速控制
    /// </summary>
    public class PIDController
    {
        private double _lastError = 0;
        private double _integral = 0;
        private DateTime _lastTime = DateTime.Now;

        public double Kp { get; set; } = 1.5;      // 比例系数
        public double Ki { get; set; } = 0.3;      // 积分系数
        public double Kd { get; set; } = 0.1;      // 微分系数

        public double MaxOutput { get; set; } = 100;    // 最大输出
        public double MinOutput { get; set; } = -100;   // 最小输出

        public double IntegralMax { get; set; } = 50;   // 积分限幅上限
        public double IntegralMin { get; set; } = -50;  // 积分限幅下限

        /// <summary>
        /// 计算 PID 输出
        /// </summary>
        /// <param name="setpoint">目标值（目标速度）</param>
        /// <param name="feedback">反馈值（实际速度）</param>
        /// <returns>控制输出</returns>
        public double Calculate(double setpoint, double feedback)
        {
            // 计算误差
            double error = setpoint - feedback;

            // 计算时间差 (秒)
            DateTime now = DateTime.Now;
            double dt = (now - _lastTime).TotalSeconds;
            _lastTime = now;

            if (dt <= 0) dt = 0.001; // 防止除以零

            // 比例项
            double pTerm = Kp * error;

            // 积分项（带限幅和抗饱和）
            _integral += error * dt;
            if (_integral > IntegralMax) _integral = IntegralMax;
            if (_integral < IntegralMin) _integral = IntegralMin;
            double iTerm = Ki * _integral;

            // 微分项
            double derivative = (error - _lastError) / dt;
            double dTerm = Kd * derivative;

            _lastError = error;

            // 计算总输出
            double output = pTerm + iTerm + dTerm;

            // 输出限幅
            if (output > MaxOutput) output = MaxOutput;
            if (output < MinOutput) output = MinOutput;

            return output;
        }

        /// <summary>
        /// 重置 PID 控制器状态
        /// </summary>
        public void Reset()
        {
            _lastError = 0;
            _integral = 0;
            _lastTime = DateTime.Now;
        }
    }
}
