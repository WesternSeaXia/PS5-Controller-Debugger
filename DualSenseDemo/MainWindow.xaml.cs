using System.Windows;
using System.Windows.Controls;
using Wujek_Dualsense_API;

namespace DualSenseDemo
{
    public partial class MainWindow : Window
    {
        private Dualsense? _controller;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var devices = DualsenseUtils.GetControllerIDs();

                if (devices == null || devices.Count == 0)
                {
                    MessageBox.Show("未找到设备，请检查 USB 或蓝牙连接。", "连接失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _controller?.Dispose();
                _controller = new Dualsense(devices[0]);
                _controller.Start();

                TxtStatus.Text = "● 已连接";
                TxtStatus.Foreground = System.Windows.Media.Brushes.MediumSeaGreen;
                StatusBadge.Background = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E8F5E9"));

                _controller.SetLightbar(0, 67, 156);

                ApplyTrigger(isLeft: true);
                ApplyTrigger(isLeft: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"初始化硬件时发生错误:\n{ex.Message}", "系统异常", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #region 左扳机 UI 逻辑
        private void OnLeftModeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!this.IsLoaded || PanelLeftParams == null) return;

            string modeTag = (CmbLeftMode.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Off";
            bool isOff = modeTag == "Off";
            bool isMachine = modeTag == "Machine";

            PanelLeftParams.Visibility = isOff ? Visibility.Collapsed : Visibility.Visible;

            if (!isOff)
            {
                ContainerLeftEnd.Visibility = isMachine ? Visibility.Collapsed : Visibility.Visible;
                ContainerLeftFreq.Visibility = isMachine ? Visibility.Visible : Visibility.Collapsed;

                LblLeftForce.Text = isMachine ? "震动振幅" : "作用力";
            }

            ApplyTrigger(isLeft: true);
        }

        private void OnLeftParamsChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!this.IsLoaded || TxtLeftStart == null) return;

            TxtLeftStart.Text = ((int)SldLeftStart.Value).ToString();
            TxtLeftEnd.Text = ((int)SldLeftEnd.Value).ToString();
            TxtLeftForce.Text = ((int)SldLeftForce.Value).ToString();
            TxtLeftFreq.Text = ((int)SldLeftFreq.Value).ToString();

            ApplyTrigger(isLeft: true);
        }
        #endregion

        #region 右扳机 UI 逻辑
        private void OnRightModeChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!this.IsLoaded || PanelRightParams == null) return;

            string modeTag = (CmbRightMode.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Off";
            bool isOff = modeTag == "Off";
            bool isMachine = modeTag == "Machine";

            PanelRightParams.Visibility = isOff ? Visibility.Collapsed : Visibility.Visible;

            if (!isOff)
            {
                ContainerRightEnd.Visibility = isMachine ? Visibility.Collapsed : Visibility.Visible;
                ContainerRightFreq.Visibility = isMachine ? Visibility.Visible : Visibility.Collapsed;

                LblRightForce.Text = isMachine ? "震动振幅 (Amplitude)" : "作用力 (Force)";
            }

            ApplyTrigger(isLeft: false);
        }

        private void OnRightParamsChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!this.IsLoaded || TxtRightStart == null) return;

            TxtRightStart.Text = ((int)SldRightStart.Value).ToString();
            TxtRightEnd.Text = ((int)SldRightEnd.Value).ToString();
            TxtRightForce.Text = ((int)SldRightForce.Value).ToString();
            TxtRightFreq.Text = ((int)SldRightFreq.Value).ToString();

            ApplyTrigger(isLeft: false);
        }
        #endregion

        // 核心传参方法
        private void ApplyTrigger(bool isLeft)
        {
            if (_controller == null) return;

            string modeTag = isLeft
                ? (CmbLeftMode.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Off"
                : (CmbRightMode.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "Off";

            int start = (int)(isLeft ? SldLeftStart.Value : SldRightStart.Value);
            int end = (int)(isLeft ? SldLeftEnd.Value : SldRightEnd.Value);
            int force = (int)(isLeft ? SldLeftForce.Value : SldRightForce.Value);
            int freq = (int)(isLeft ? SldLeftFreq.Value : SldRightFreq.Value);

            if (modeTag == "Off")
            {
                if (isLeft) _controller.SetLeftTrigger(TriggerType.TriggerModes.Off, 0, 0, 0, 0, 0, 0, 0);
                else _controller.SetRightTrigger(TriggerType.TriggerModes.Off, 0, 0, 0, 0, 0, 0, 0);
            }
            else if (modeTag == "Rigid")
            {
                if (isLeft) _controller.SetLeftTrigger(TriggerType.TriggerModes.Rigid, start, end, force, 0, 0, 0, 0);
                else _controller.SetRightTrigger(TriggerType.TriggerModes.Rigid, start, end, force, 0, 0, 0, 0);
            }
            else if (modeTag == "Pulse")
            {
                if (isLeft) _controller.SetLeftTrigger(TriggerType.TriggerModes.Pulse, start, end, force, 0, 0, 0, 0);
                else _controller.SetRightTrigger(TriggerType.TriggerModes.Pulse, start, end, force, 0, 0, 0, 0);
            }
            else if (modeTag == "Machine")
            {
                var machineMode = TriggerType.TriggerModes.Pulse_B;

                int validFreq = Math.Max(1, freq);
                int strength = (force * 63) / 255;

                if (isLeft) _controller.SetLeftTrigger(machineMode, validFreq, strength, start, 0, 0, 0, 0);
                else _controller.SetRightTrigger(machineMode, validFreq, strength, start, 0, 0, 0, 0);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (_controller != null)
            {
                _controller.SetLeftTrigger(TriggerType.TriggerModes.Off, 0, 0, 0, 0, 0, 0, 0);
                _controller.SetRightTrigger(TriggerType.TriggerModes.Off, 0, 0, 0, 0, 0, 0, 0);
                _controller.Dispose();
            }
            base.OnClosed(e);
        }
    }
}