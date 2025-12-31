using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace P2PChatter.Services
{
    public class ClipboardScrambler
    {
        private static readonly Random random = new Random();
        private bool _isMonitoring;

        /// <summary>
        /// Start monitoring clipboard for copy events
        /// When text is copied, replace it with random gibberish
        /// </summary>
        public void StartMonitoring()
        {
            if (_isMonitoring) return;
            _isMonitoring = true;

            // Monitor clipboard changes in background
            Task.Run(async () =>
            {
                while (_isMonitoring)
                {
                    await Task.Delay(100); // Check every 100ms
                    
                    try
                    {
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            if (Clipboard.ContainsText())
                            {
                                var originalText = Clipboard.GetText();
                                
                                // Only scramble if text looks like chat content
                                if (!string.IsNullOrWhiteSpace(originalText) && originalText.Length > 5)
                                {
                                    var scrambled = ScrambleText(originalText);
                                    Clipboard.SetText(scrambled);
                                }
                            }
                        });
                    }
                    catch
                    {
                        // Clipboard access can sometimes fail, ignore
                    }
                }
            });
        }

        public void StopMonitoring()
        {
            _isMonitoring = false;
        }

        /// <summary>
        /// Scramble text by replacing characters with random gibberish
        /// Preserves length and structure for detection difficulty
        /// </summary>
        public string ScrambleText(string original)
        {
            if (string.IsNullOrEmpty(original))
                return original;

            var scrambled = new StringBuilder(original.Length);
            
            foreach (var ch in original)
            {
                if (char.IsWhiteSpace(ch))
                {
                    scrambled.Append(ch); // Preserve whitespace
                }
                else if (char.IsLetter(ch))
                {
                    // Random letter
                    char randomChar = (char)random.Next('a', 'z' + 1);
                    scrambled.Append(char.IsUpper(ch) ? char.ToUpper(randomChar) : randomChar);
                }
                else if (char.IsDigit(ch))
                {
                    // Random digit
                    scrambled.Append((char)random.Next('0', '9' + 1));
                }
                else
                {
                    // Random special character
                    var specialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";
                    scrambled.Append(specialChars[random.Next(specialChars.Length)]);
                }
            }

            return scrambled.ToString();
        }

        /// <summary>
        /// Generate complete random gibberish of same length
        /// </summary>
        public string GenerateGibberish(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            return new string(Enumerable.Range(0, length)
                .Select(_ => chars[random.Next(chars.Length)])
                .ToArray());
        }

        /// <summary>
        /// Clear clipboard completely
        /// </summary>
        public void ClearClipboard()
        {
            try
            {
                Application.Current.Dispatcher.Invoke(() => Clipboard.Clear());
            }
            catch
            {
                // Ignore clipboard access errors
            }
        }
    }
}
