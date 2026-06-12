# 伺服电机控制系统

一个使用 C# 开发的伺服电机控制界面，支持 PID 恒速控制。

## 功能特性

- ✅ **PID 恒速控制** - 精确的速度闭环控制
- ✅ **实时数据显示** - 速度、转矩、温度等参数监测
- ✅ **参数动态调整** - 在线修改 PID 参数
- ✅ **数据记录** - 保存控制数据供后期分析
- ✅ **通信支持** - 串口通信与伺服驱动器交互
- ✅ **用户界面** - WPF 现代化界面设计

## 项目结构

```
ser-w/
├── ServoControl/              # 主应用项目
│   ├── App.xaml             # 应用配置
│   ├── App.xaml.cs          # 应用代码
│   ├── MainWindow.xaml      # 主窗口界面
│   ├── MainWindow.xaml.cs   # 主窗口代码
│   ├── Properties/          # 项目属性
│   └── ServoControl.csproj  # 项目文件
├── ServoControl.Core/        # 核心业务逻辑
│   ├── PIDController.cs     # PID 控制器
│   ├── ServoMotor.cs        # 伺服电机模型
│   ├── CommunicationService.cs # 通信服务
│   └── ServoControl.Core.csproj
├── ServoControl.sln         # 解决方案文件
└── README.md                # 项目说明
```

## 快速开始

### 系统要求
- .NET 6.0 或更高版本
- Visual Studio 2022 或 Visual Studio Code
- Windows 10/11

### 编译运行

```bash
# 克隆项目
git clone https://github.com/cheng463326075-cmyk/ser-w.git
cd ser-w

# 编译
dotnet build

# 运行
dotnet run --project ServoControl/ServoControl.csproj
```

## 核心模块说明

### 1. PID 控制器 (PIDController.cs)
- 标准 PID 算法实现
- 支持参数动态调整
- 积分限幅与抗饱和
- 微分先行（可选）

### 2. 伺服电机 (ServoMotor.cs)
- 电机模型封装
- 状态管理
- 保护机制

### 3. 通信服务 (CommunicationService.cs)
- 串口通信
- 协议解析
- 数据同步

## 配置参数

编辑 `config.json` 配置 PID 参数和通信设置：

```json
{
  "SerialPort": "COM3",
  "BaudRate": 115200,
  "PIDParameters": {
    "Kp": 1.5,
    "Ki": 0.3,
    "Kd": 0.1,
    "MaxOutput": 100
  }
}
```

## 使用说明

1. **连接电机** - 选择串口并点击连接按钮
2. **设置目标速度** - 输入目标 RPM 值
3. **调节 PID 参数** - 微调 Kp、Ki、Kd 以获得最佳响应
4. **启动控制** - 点击启动按钮开始恒速控制
5. **监测数据** - 实时观察速度曲线和控制状态

## 许可证

MIT
