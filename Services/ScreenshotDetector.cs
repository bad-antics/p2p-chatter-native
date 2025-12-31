using System;
using System.Runtime.InteropServices;
using System.Windows.Input;

namespace P2PChatter.Services
{
    public class ScreenshotDetector
    {
        public event EventHandler<ScreenshotDetectedEventArgs>? ScreenshotDetected;

        private bool _isMonitoring;

        /// <summary>
        /// 5-Method Screenshot Detection System:
        /// 1. PrintScreen key
        /// 2. Shift + PrintScreen
        /// 3. Win + Shift + S (Windows Snipping Tool)
        /// 4. Alt + PrintScreen
        /// 5. Window deactivation (tab switching detection)
        /// </summary>

        public void StartMonitoring()
        {
            if (_isMonitoring) return;
            _isMonitoring = true;

            // Hook into keyboard events
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                System.Windows.Application.Current.MainWindow.KeyDown += OnKeyDown;
                System.Windows.Application.Current.MainWindow.Deactivated += OnWindowDeactivated;
            });
        }

        public void StopMonitoring()
        {
            if (!_isMonitoring) return;
            _isMonitoring = false;

            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                if (System.Windows.Application.Current.MainWindow != null)
                {
                    System.Windows.Application.Current.MainWindow.KeyDown -= OnKeyDown;
                    System.Windows.Application.Current.MainWindow.Deactivated -= OnWindowDeactivated;
                }
            });
        }

        private void OnKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            var modifiers = Keyboard.Modifiers;
            var key = e.Key;

            // Method 1: PrintScreen alone
            if (key == Key.PrintScreen && modifiers == ModifierKeys.None)
            {
                RaiseScreenshotDetected(ScreenshotMethod.PrintScreen);
            }
            // Method 2: Shift + PrintScreen
            else if (key == Key.PrintScreen && modifiers.HasFlag(ModifierKeys.Shift))
            {
                RaiseScreenshotDetected(ScreenshotMethod.ShiftPrintScreen);
            }
            // Method 3: Win + Shift + S (Snipping Tool)
            else if (key == Key.S && 
                     modifiers.HasFlag(ModifierKeys.Windows) && 
                     modifiers.HasFlag(ModifierKeys.Shift))
            {
                RaiseScreenshotDetected(ScreenshotMethod.WindowsSnippingTool);
            }
            // Method 4: Alt + PrintScreen
            else if (key == Key.PrintScreen && modifiers.HasFlag(ModifierKeys.Alt))
            {
                RaiseScreenshotDetected(ScreenshotMethod.AltPrintScreen);
            }
        }

        private void OnWindowDeactivated(object? sender, EventArgs e)
        {
            // Method 5: Window deactivation (potential tab switching to screenshot tool)
            RaiseScreenshotDetected(ScreenshotMethod.WindowDeactivated);
        }

        private void RaiseScreenshotDetected(ScreenshotMethod method)
        {
            ScreenshotDetected?.Invoke(this, new ScreenshotDetectedEventArgs
            {
                Method = method,
                Timestamp = DateTime.Now,
                Action = "Screenshot attempt detected - messages may be compromised"
            });
        }
    }

    public enum ScreenshotMethod
    {
        PrintScreen,
        ShiftPrintScreen,
        WindowsSnippingTool,
        AltPrintScreen,
        WindowDeactivated
    }

    public class ScreenshotDetectedEventArgs : EventArgs
    {
        public ScreenshotMethod Method { get; set; }
        public DateTime Timestamp { get; set; }
        public string Action { get; set; } = string.Empty;
    }
}
