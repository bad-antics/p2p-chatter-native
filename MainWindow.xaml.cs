using P2PChatter.Models;
using P2PChatter.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace P2PChatter
{
    public partial class MainWindow : Window
    {
        private readonly AuthService _authService;
        private readonly EncryptionService _encryptionService;
        private readonly MessageStore _messageStore;
        private readonly ScreenshotDetector _screenshotDetector;
        private readonly ClipboardScrambler _clipboardScrambler;

        private User? _currentUser;
        private Conversation? _activeConversation;
        private ObservableCollection<Conversation> _conversations;
        private byte[] _encryptionKey;

        private bool _isEncryptionEnabled = true;
        private bool _isScreenshotDetectionEnabled = true;
        private bool _isCopyScrambleEnabled = true;

        public MainWindow()
        {
            InitializeComponent();

            // Initialize services
            _authService = new AuthService();
            _encryptionService = new EncryptionService();
            _messageStore = new MessageStore();
            _screenshotDetector = new ScreenshotDetector();
            _clipboardScrambler = new ClipboardScrambler();
            _conversations = new ObservableCollection<Conversation>();
            _encryptionKey = _encryptionService.GenerateKey();

            // Setup events
            _screenshotDetector.ScreenshotDetected += OnScreenshotDetected;
            Loaded += MainWindow_Loaded;
            Closing += MainWindow_Closing;

            // Initialize UI
            ConversationsList.ItemsSource = _conversations;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Check if user exists
            if (_authService.UserExists())
            {
                var user = _authService.GetCurrentUser();
                if (user != null)
                {
                    _currentUser = user;
                    ShowMainInterface();
                    LoadConversations();
                }
            }

            // Start security features
            if (_isScreenshotDetectionEnabled)
                _screenshotDetector.StartMonitoring();

            if (_isCopyScrambleEnabled)
                _clipboardScrambler.StartMonitoring();
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            _screenshotDetector.StopMonitoring();
            _clipboardScrambler.StopMonitoring();
            _authService.Logout();
        }

        #region Window Controls

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            }
            else
            {
                DragMove();
            }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        #endregion

        #region Authentication

        private void AutoRegister_Click(object sender, RoutedEventArgs e)
        {
            var (success, user, error) = _authService.Register();
            
            if (success && user != null)
            {
                _currentUser = user;
                LoginMessage.Foreground = new SolidColorBrush((Color)FindResource("SuccessColor"));
                LoginMessage.Text = $"Account created!\nUsername: {user.Username}\nPassword: (copied to clipboard)";
                
                // Copy password to clipboard
                Clipboard.SetText(user.Password);
                
                ShowMainInterface();
                LoadConversations();
            }
            else
            {
                LoginMessage.Foreground = new SolidColorBrush((Color)FindResource("DangerColor"));
                LoginMessage.Text = $"Error: {error}";
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var username = LoginUsername.Text;
            var password = LoginPassword.Password;

            var (success, user, error) = _authService.Login(username, password);
            
            if (success && user != null)
            {
                _currentUser = user;
                ShowMainInterface();
                LoadConversations();
            }
            else
            {
                LoginMessage.Foreground = new SolidColorBrush((Color)FindResource("DangerColor"));
                LoginMessage.Text = $"Error: {error}";
            }
        }

        private void ShowMainInterface()
        {
            LoginOverlay.Visibility = Visibility.Collapsed;
            
            if (_currentUser != null)
            {
                UsernameText.Text = _currentUser.Username;
                StatusText.Text = "● Online";
                StatusText.Foreground = new SolidColorBrush((Color)FindResource("SuccessColor"));
                NetworkStatus.Text = "Connected";
                NetworkStatus.Foreground = new SolidColorBrush((Color)FindResource("SuccessColor"));
            }
        }

        #endregion

        #region Messaging

        private void LoadConversations()
        {
            _conversations.Clear();
            var conversationIds = _messageStore.GetAllConversationIds();
            
            foreach (var id in conversationIds)
            {
                var messages = _messageStore.GetLatestMessages(id, 1);
                var conversation = new Conversation
                {
                    Id = id,
                    ParticipantUsername = $"User_{id.Substring(0, 6)}",
                    UnreadCount = _messageStore.GetUnreadCount(id),
                    IsActive = true,
                    IsEncrypted = _isEncryptionEnabled
                };
                
                if (messages.Any())
                {
                    conversation.LastMessage = messages.Last().Content;
                    conversation.LastMessageTime = messages.Last().Timestamp;
                }
                
                _conversations.Add(conversation);
            }
        }

        private void ConversationsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ConversationsList.SelectedItem is Conversation conversation)
            {
                _activeConversation = conversation;
                LoadMessages(conversation.Id);
                
                ChatUsername.Text = conversation.ParticipantUsername;
                ChatStatus.Text = conversation.IsActive ? "● Online - Encrypted" : "○ Offline";
                ChatStatus.Foreground = new SolidColorBrush(
                    conversation.IsActive ? (Color)FindResource("SuccessColor") : (Color)FindResource("DangerColor")
                );
            }
        }

        private void LoadMessages(string conversationId)
        {
            MessagesList.Items.Clear();
            var messages = _messageStore.GetLatestMessages(conversationId, 50);
            
            foreach (var message in messages)
            {
                var border = new Border
                {
                    Margin = new Thickness(0, 5, 0, 5),
                    Padding = new Thickness(12, 8, 12, 8),
                    Background = new SolidColorBrush((Color)FindResource("SurfaceColor")),
                    BorderBrush = new SolidColorBrush((Color)FindResource("PrimaryColor")),
                    BorderThickness = new Thickness(message.IsSentByMe ? 2 : 0, 0, 0, 0),
                    CornerRadius = new CornerRadius(4),
                    HorizontalAlignment = message.IsSentByMe ? HorizontalAlignment.Right : HorizontalAlignment.Left,
                    MaxWidth = 600
                };

                var stackPanel = new StackPanel();
                
                var headerPanel = new StackPanel 
                { 
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(0, 0, 0, 4)
                };
                
                headerPanel.Children.Add(new TextBlock
                {
                    Text = message.SenderUsername,
                    FontWeight = FontWeights.Bold,
                    FontSize = 12,
                    Foreground = new SolidColorBrush((Color)FindResource("SecondaryColor"))
                });
                
                headerPanel.Children.Add(new TextBlock
                {
                    Text = $" • {message.FormattedTime}",
                    FontSize = 10,
                    Foreground = new SolidColorBrush((Color)FindResource("SecondaryColor")),
                    Opacity = 0.7,
                    Margin = new Thickness(5, 0, 0, 0)
                });
                
                stackPanel.Children.Add(headerPanel);
                stackPanel.Children.Add(new TextBlock
                {
                    Text = message.Content,
                    TextWrapping = TextWrapping.Wrap,
                    FontSize = 13,
                    Foreground = new SolidColorBrush((Color)FindResource("TextColor"))
                });

                if (message.IsEncrypted)
                {
                    stackPanel.Children.Add(new TextBlock
                    {
                        Text = "🔒 Encrypted",
                        FontSize = 9,
                        Foreground = new SolidColorBrush((Color)FindResource("SuccessColor")),
                        Margin = new Thickness(0, 4, 0, 0)
                    });
                }

                border.Child = stackPanel;
                MessagesList.Items.Add(border);
            }

            // Scroll to bottom
            MessagesScrollViewer.ScrollToBottom();
        }

        private void SendMessage_Click(object sender, RoutedEventArgs e)
        {
            SendCurrentMessage();
        }

        private void MessageInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendCurrentMessage();
            }
        }

        private void SendCurrentMessage()
        {
            if (_activeConversation == null || string.IsNullOrWhiteSpace(MessageInput.Text) || 
                MessageInput.Text == "Type a message...")
                return;

            var messageContent = MessageInput.Text;
            
            // Encrypt if enabled
            if (_isEncryptionEnabled)
            {
                messageContent = _encryptionService.EncryptMessage(messageContent, _encryptionKey);
            }

            var message = new Message
            {
                ConversationId = _activeConversation.Id,
                SenderId = _currentUser?.Id ?? "local",
                SenderUsername = _currentUser?.Username ?? "You",
                Content = messageContent,
                IsEncrypted = _isEncryptionEnabled,
                IsSentByMe = true,
                Timestamp = DateTime.Now
            };

            _messageStore.StoreMessage(message);
            LoadMessages(_activeConversation.Id);
            
            MessageInput.Text = string.Empty;
        }

        private void MessageInput_GotFocus(object sender, RoutedEventArgs e)
        {
            if (MessageInput.Text == "Type a message...")
            {
                MessageInput.Text = string.Empty;
            }
        }

        private void MessageInput_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MessageInput.Text))
            {
                MessageInput.Text = "Type a message...";
            }
        }

        #endregion

        #region Security Features

        private void ToggleEncryption_Click(object sender, MouseButtonEventArgs e)
        {
            _isEncryptionEnabled = !_isEncryptionEnabled;
            
            if (_isEncryptionEnabled)
            {
                EncryptionIndicator.Background = new SolidColorBrush((Color)FindResource("SuccessColor"));
                EncryptionIndicator.BorderBrush = new SolidColorBrush((Color)FindResource("SuccessColor"));
                AnimateToggle(EncryptionToggle, true);
            }
            else
            {
                EncryptionIndicator.Background = new SolidColorBrush((Color)FindResource("DangerColor"));
                EncryptionIndicator.BorderBrush = new SolidColorBrush((Color)FindResource("DangerColor"));
                AnimateToggle(EncryptionToggle, false);
            }
        }

        private void ToggleScreenshot_Click(object sender, MouseButtonEventArgs e)
        {
            _isScreenshotDetectionEnabled = !_isScreenshotDetectionEnabled;
            
            if (_isScreenshotDetectionEnabled)
            {
                _screenshotDetector.StartMonitoring();
                ScreenshotIndicator.Background = new SolidColorBrush((Color)FindResource("SuccessColor"));
                ScreenshotIndicator.BorderBrush = new SolidColorBrush((Color)FindResource("SuccessColor"));
                AnimateToggle(ScreenshotToggle, true);
            }
            else
            {
                _screenshotDetector.StopMonitoring();
                ScreenshotIndicator.Background = new SolidColorBrush((Color)FindResource("DangerColor"));
                ScreenshotIndicator.BorderBrush = new SolidColorBrush((Color)FindResource("DangerColor"));
                AnimateToggle(ScreenshotToggle, false);
            }
        }

        private void ToggleScramble_Click(object sender, MouseButtonEventArgs e)
        {
            _isCopyScrambleEnabled = !_isCopyScrambleEnabled;
            
            if (_isCopyScrambleEnabled)
            {
                _clipboardScrambler.StartMonitoring();
                ScrambleIndicator.Background = new SolidColorBrush((Color)FindResource("SuccessColor"));
                ScrambleIndicator.BorderBrush = new SolidColorBrush((Color)FindResource("SuccessColor"));
                AnimateToggle(ScrambleToggle, true);
            }
            else
            {
                _clipboardScrambler.StopMonitoring();
                ScrambleIndicator.Background = new SolidColorBrush((Color)FindResource("DangerColor"));
                ScrambleIndicator.BorderBrush = new SolidColorBrush((Color)FindResource("DangerColor"));
                AnimateToggle(ScrambleToggle, false);
            }
        }

        private void AnimateToggle(UIElement toggle, bool toRight)
        {
            var animation = new ThicknessAnimation
            {
                To = toRight ? new Thickness(0, 0, 3, 0) : new Thickness(3, 0, 0, 0),
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            
            toggle.BeginAnimation(MarginProperty, animation);
        }

        private void OnScreenshotDetected(object? sender, ScreenshotDetectedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                var alert = MessageBox.Show(
                    $"Screenshot attempt detected!\nMethod: {e.Method}\n\nMessages may be compromised.",
                    "Security Alert",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
            });
        }

        #endregion

        #region UI Controls

        private void NewChat_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Window
            {
                Title = "New Conversation",
                Width = 400,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = new SolidColorBrush((Color)FindResource("BackgroundColor")),
                Foreground = new SolidColorBrush((Color)FindResource("TextColor"))
            };

            var stackPanel = new StackPanel { Margin = new Thickness(20) };
            
            stackPanel.Children.Add(new TextBlock 
            { 
                Text = "USERNAME", 
                FontSize = 10, 
                Foreground = new SolidColorBrush((Color)FindResource("SecondaryColor")),
                Margin = new Thickness(0, 0, 0, 5)
            });
            
            var usernameBox = new TextBox 
            { 
                Height = 40,
                Background = new SolidColorBrush((Color)FindResource("SurfaceColor")),
                Foreground = new SolidColorBrush((Color)FindResource("TextColor")),
                BorderBrush = new SolidColorBrush((Color)FindResource("PrimaryColor")),
                BorderThickness = new Thickness(2),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 20)
            };
            
            stackPanel.Children.Add(usernameBox);
            
            var connectBtn = new Button 
            { 
                Content = "CONNECT",
                Height = 40,
                Margin = new Thickness(0, 10, 0, 0)
            };
            
            connectBtn.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(usernameBox.Text))
                {
                    var newConversation = new Conversation
                    {
                        Id = Guid.NewGuid().ToString(),
                        ParticipantUsername = usernameBox.Text,
                        IsActive = true,
                        IsEncrypted = _isEncryptionEnabled
                    };
                    
                    _conversations.Add(newConversation);
                    dialog.Close();
                }
            };
            
            stackPanel.Children.Add(connectBtn);
            dialog.Content = stackPanel;
            dialog.ShowDialog();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Settings panel - Coming soon!", "Settings", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ThemeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeSelector.SelectedItem is ComboBoxItem item && item.Tag is string tag)
            {
                var themeUri = new Uri($"Themes/{tag}Theme.xaml", UriKind.Relative);
                var theme = new ResourceDictionary { Source = themeUri };
                
                Resources.MergedDictionaries.Clear();
                Resources.MergedDictionaries.Add(theme);
            }
        }

        #endregion
    }
}