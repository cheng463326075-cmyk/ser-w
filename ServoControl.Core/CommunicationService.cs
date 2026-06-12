using System;
using System.IO.Ports;
using System.Text;

namespace ServoControl.Core
{
    /// <summary>
    /// 串口通信服务
    /// </summary>
    public class CommunicationService : IDisposable
    {
        private SerialPort? _serialPort;
        private bool _isConnected = false;

        public bool IsConnected => _isConnected;

        public event EventHandler<string>? DataReceived;
        public event EventHandler<Exception>? ErrorOccurred;

        /// <summary>
        /// 连接到串口设备
        /// </summary>
        public bool Connect(string portName, int baudRate = 115200)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                    _serialPort.Close();

                _serialPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
                {
                    ReadTimeout = 1000,
                    WriteTimeout = 1000
                };

                _serialPort.DataReceived += SerialPort_DataReceived;
                _serialPort.ErrorReceived += SerialPort_ErrorReceived;

                _serialPort.Open();
                _isConnected = true;
                return true;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex);
                _isConnected = false;
                return false;
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public void Disconnect()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
                _isConnected = false;
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        public void SendData(string data)
        {
            if (!_isConnected || _serialPort == null)
                throw new InvalidOperationException("串口未连接");

            try
            {
                _serialPort.WriteLine(data);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex);
            }
        }

        /// <summary>
        /// 获取可用的串口列表
        /// </summary>
        public static string[] GetAvailablePorts()
        {
            return SerialPort.GetPortNames();
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (_serialPort == null) return;

            try
            {
                string data = _serialPort.ReadLine();
                DataReceived?.Invoke(this, data);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, ex);
            }
        }

        private void SerialPort_ErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            ErrorOccurred?.Invoke(this, new Exception($"串口错误: {e.EventType}"));
        }

        public void Dispose()
        {
            Disconnect();
            _serialPort?.Dispose();
        }
    }
}
