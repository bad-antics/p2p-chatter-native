# P2P Chatter Native - C# WPF Rebuild Plan

## 🎯 Project Goal
Rebuild the Electron-based p2p-chatter-desktop as a native C# WPF application using the same architecture and styling as BlackFlag Desktop.

## ✨ Feature Parity from Electron Version

### Core Features to Implement
1. **5 Hacker Themes** (Matrix Green, Neon Cyberpunk, Terminal Blue, Dark Red Hacker, Violet Synthwave)
2. **End-to-End Encryption** (AES-256-GCM with toggle)
3. **Screenshot Detection** (5-method system)
4. **Copy Text Scrambling** (random gibberish on clipboard)
5. **P2P Messaging** (peer-to-peer connections)
6. **Auto-Generated Credentials** (username/password generator)
7. **CAPTCHA System** (5-level difficulty)
8. **Network Control** (Tor/VPN status simulation)
9. **Discord-Style Layout** (sidebar + chat area)
10. **CRT/Scanline Effects** (retro terminal aesthetic)
11. **Conversation Management** (multiple concurrent chats)
12. **Message Persistence** (local storage)

## 🏗️ Architecture Plan

### Project Structure
```
P2PChatter/
├── Models/
│   ├── User.cs
│   ├── Message.cs
│   ├── Conversation.cs
│   └── Theme.cs
├── Services/
│   ├── AuthService.cs
│   ├── EncryptionService.cs
│   ├── CaptchaService.cs
│   ├── MessageStore.cs
│   ├── ScreenshotDetector.cs
│   └── ClipboardScrambler.cs
├── Views/
│   ├── LoginPage.xaml/cs
│   ├── ChatPage.xaml/cs
│   └── SettingsPage.xaml/cs
├── Themes/
│   ├── MatrixTheme.xaml
│   ├── CyberpunkTheme.xaml
│   ├── TerminalTheme.xaml
│   ├── RedlineTheme.xaml
│   └── SynthwaveTheme.xaml
└── MainWindow.xaml/cs
```

### Technology Stack
- **.NET 8.0 Windows Desktop**
- **WPF** (Windows Presentation Foundation)
- **System.Security.Cryptography** (AES-256-GCM)
- **System.IO** (local storage)
- **System.Windows.Forms** (screenshot detection)

## 🎨 Theme Definitions

### 1. Matrix Theme (Default)
- Primary: `#00ff00` (Terminal Green)
- Background: `#000000`
- Text: `#00ff00`
- CRT scanline effects

### 2. Cyberpunk Theme
- Primary: `#ff006e` (Hot Pink)
- Secondary: `#00d9ff` (Cyan)
- Background: `#0a0a1a`
- Neon glow effects

### 3. Terminal Theme
- Primary: `#00aaff` (Console Blue)
- Secondary: `#ffff00` (Yellow)
- Background: `#001122`

### 4. Redline Theme
- Primary: `#ff3333` (Red)
- Secondary: `#ffaa00` (Amber)
- Background: `#1a0000`

### 5. Synthwave Theme
- Primary: `#ff00ff` (Magenta)
- Secondary: `#00ffff` (Cyan)
- Background: `#1a0028`

## 🔐 Security Implementation

### Encryption Service
```csharp
// AES-256-GCM encryption
public class EncryptionService
{
    public byte[] Encrypt(string plaintext, byte[] key)
    public string Decrypt(byte[] ciphertext, byte[] key)
    public (string publicKey, string privateKey) GenerateKeyPair()
}
```

### Screenshot Detection
```csharp
// 5-method detection system
public class ScreenshotDetector
{
    private void DetectPrintScreen()      // PrintScreen key
    private void DetectShiftPrintScreen() // Shift+PrintScreen
    private void DetectWindowsSnip()      // Win+Shift+S
    private void DetectAltPrintScreen()   // Alt+PrintScreen
    private void DetectWindowBlur()       // Tab switching
}
```

### Clipboard Scrambling
```csharp
public class ClipboardScrambler
{
    public string ScrambleText(string original)
    {
        // Random character replacement
        var random = new Random();
        return new string(original.Select(c => 
            (char)random.Next(33, 127)).ToArray());
    }
}
```

## 💬 Messaging System

### Message Model
```csharp
public class Message
{
    public string Id { get; set; }
    public string ConversationId { get; set; }
    public string SenderId { get; set; }
    public string Content { get; set; }  // Encrypted
    public bool IsEncrypted { get; set; }
    public DateTime Timestamp { get; set; }
    public bool IsRead { get; set; }
}
```

### Message Store
```csharp
public class MessageStore
{
    private readonly string _dataPath;
    
    public void StoreMessage(Message message)
    public List<Message> GetMessages(string conversationId)
    public void DeleteConversation(string conversationId)
}
```

## 🎮 UI Components

### Main Window Layout
```xaml
<Grid>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="260"/>  <!-- Sidebar -->
        <ColumnDefinition Width="*"/>     <!-- Chat Area -->
    </Grid.ColumnDefinitions>
    
    <!-- Sidebar -->
    <StackPanel Grid.Column="0" Background="{DynamicResource SurfaceBrush}">
        <TextBlock Text="USER INFO"/>
        <TextBlock Text="CONVERSATIONS"/>
        <TextBlock Text="CONNECT TO USER"/>
    </StackPanel>
    
    <!-- Chat Area -->
    <Grid Grid.Column="1">
        <Grid.RowDefinitions>
            <RowDefinition Height="50"/>    <!-- Header -->
            <RowDefinition Height="*"/>     <!-- Messages -->
            <RowDefinition Height="Auto"/>  <!-- Input -->
        </Grid.RowDefinitions>
    </Grid>
</Grid>
```

## 🚀 Implementation Phases

### Phase 1: Core Application ✅
- Create WPF project
- Set up project structure
- Add NuGet packages
- Create models

### Phase 2: Themes (Next)
- Implement 5 theme resource dictionaries
- Add theme switcher
- CRT/scanline effects

### Phase 3: Authentication
- Login/signup pages
- Username/password generation
- CAPTCHA system
- Token management

### Phase 4: Encryption
- AES-256-GCM implementation
- Key generation
- Message encryption/decryption
- Toggle functionality

### Phase 5: Messaging
- P2P connection simulation
- Message sending/receiving
- Conversation management
- Message persistence

### Phase 6: Security Features
- Screenshot detection (5 methods)
- Clipboard scrambling
- Network control
- Security alerts

### Phase 7: Polish
- Animations
- Glow effects
- Performance optimization
- Testing

## 📦 NuGet Packages Required
- None (all built-in .NET libraries)
- System.Security.Cryptography (included)
- System.IO (included)
- System.Windows.Forms (for clipboard/screenshot)

## 🎯 Success Criteria
- ✅ All 52+ features from Electron version
- ✅ Single-file executable (~150 MB)
- ✅ Same UI/UX as Electron version
- ✅ Better performance (native vs Electron)
- ✅ Smaller memory footprint
- ✅ No Node.js/Electron dependencies
- ✅ Professional BlackFlag-style implementation

## 📝 Notes
- Focus on feature parity first, then optimize
- Use BlackFlag architecture as template
- Maintain same color schemes and aesthetics
- Keep security features as priority
- Document all encryption algorithms used

---

**Created by**: antX / bad-antics  
**Original**: [p2p-chatter-desktop](https://github.com/bad-antics/p2p-chatter-desktop) (Electron)  
**Rebuild**: P2P Chatter Native (C# WPF)  
**Date**: December 31, 2025
