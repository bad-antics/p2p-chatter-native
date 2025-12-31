# P2P Chatter Native - Quick Reference

## 🚀 Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Enter` | Send message |
| `Ctrl+N` | New conversation |
| `Ctrl+T` | Change theme |
| `Ctrl+E` | Toggle encryption |
| `Ctrl+S` | Toggle screenshot detection |
| `Ctrl+C` | Copy (scrambled if enabled) |
| `Alt+F4` | Close application |

## 🔐 Security Features Quick Guide

### Encryption Toggle
```
🟢 GREEN = ON  (Messages encrypted with AES-256-GCM)
🔴 RED = OFF   (Messages sent in plaintext - NOT RECOMMENDED)
```

### Screenshot Detection
Detects 5 methods:
1. `PrintScreen` key
2. `Shift + PrintScreen`
3. `Win + Shift + S` (Snipping Tool)
4. `Alt + PrintScreen` (Active window)
5. Window deactivation (tab switching)

### Copy Scrambling
- **Enabled**: Clipboard text automatically scrambled
- **Disabled**: Text copied normally

## 🎨 Theme Colors

### Matrix Green
- Primary: `#00ff00`
- Background: `#000000`
- Feel: Classic hacker terminal

### Neon Cyberpunk
- Primary: `#ff006e` (Hot Pink)
- Secondary: `#00d9ff` (Cyan)
- Background: `#0a0a1a`
- Feel: Futuristic neon

### Terminal Blue
- Primary: `#00aaff` (Console Blue)
- Secondary: `#ffff00` (Yellow)
- Background: `#001122`
- Feel: Classic console

### Dark Red Hacker
- Primary: `#ff3333` (Red)
- Secondary: `#ffaa00` (Amber)
- Background: `#1a0000`
- Feel: Danger zone

### Violet Synthwave
- Primary: `#ff00ff` (Magenta)
- Secondary: `#00ffff` (Cyan)
- Background: `#1a0028`
- Feel: Retro 80s

## 📁 File Locations

```
%APPDATA%\P2PChatter\
├── users.json                    # Your account
└── messages\
    ├── {conversation-1}.json
    ├── {conversation-2}.json
    └── ...
```

## ⚡ Quick Commands

### First Time Setup
```
1. Launch P2PChatter.exe
2. Click "AUTO-GENERATE NEW USER"
3. Save username/password (copied to clipboard)
4. Done!
```

### Start New Chat
```
1. Click "+ NEW CHAT"
2. Enter username
3. Click "CONNECT"
4. Start messaging
```

### Export Conversation
```powershell
# Find conversation file
cd %APPDATA%\P2PChatter\messages
dir

# Copy conversation
copy {conversation-id}.json Desktop\backup.json
```

## 🛠️ Troubleshooting

### App Won't Start
- Install .NET 8.0 Runtime
- Run as Administrator
- Check Windows Defender exclusions

### Messages Not Sending
- Check encryption is enabled
- Verify conversation is active
- Restart application

### Screenshot Detection Not Working
- Check Windows permissions
- Verify toggle is green
- Try running as Administrator

### Themes Not Changing
- Select theme from dropdown
- Wait 1 second
- Restart if needed

## 📊 Performance Tips

### Reduce RAM Usage
- Close inactive conversations
- Clear old messages
- Limit concurrent chats to 5

### Speed Up Startup
- Use standalone .exe
- Don't run at startup
- Close background apps

### Optimize Storage
```powershell
# Clear all messages (WARNING: Irreversible!)
cd %APPDATA%\P2PChatter\messages
del *.json
```

## 🔒 Security Best Practices

### DO ✅
- Keep encryption enabled at all times
- Use auto-generated passwords
- Enable screenshot detection
- Enable copy scrambling
- Close app when not in use
- Use Tor/VPN for network privacy

### DON'T ❌
- Share your password
- Disable encryption
- Screenshot messages
- Copy messages to unsecure locations
- Use on public computers
- Trust unverified users

## 📞 Emergency Procedures

### Data Breach Response
```powershell
# 1. Close app immediately
taskkill /F /IM P2PChatter.exe

# 2. Delete all data
rd /S /Q "%APPDATA%\P2PChatter"

# 3. Create new account
P2PChatter.exe
# Click "AUTO-GENERATE NEW USER"
```

### Forgot Password
```
No password recovery available!
1. Delete %APPDATA%\P2PChatter\users.json
2. Create new account
3. All conversations will be lost
```

## 🎯 Feature Checklist

Before each session:
- [ ] Encryption enabled (green toggle)
- [ ] Screenshot detection enabled
- [ ] Copy scrambling enabled
- [ ] VPN/Tor connected (optional)
- [ ] Trusted network only
- [ ] No screen recording software running

## 🚨 Warning Signs

**Stop using immediately if:**
- Encryption toggle turns red unexpectedly
- Messages appear in plaintext
- Screenshot alerts appear frequently
- Unknown conversations appear
- App crashes repeatedly
- Unusual network activity

## 📈 Usage Statistics

Track in Task Manager:
- **RAM**: ~50 MB normal
- **CPU**: <1% idle, 5-10% active
- **Disk**: ~10 MB install
- **Network**: Minimal (P2P only)

## 🔗 Quick Links

- [GitHub Repository](https://github.com/bad-antics/p2p-chatter-native)
- [Report Bug](https://github.com/bad-antics/p2p-chatter-native/issues)
- [Original Electron Version](https://github.com/bad-antics/p2p-chatter-desktop)
- [Download Latest](https://github.com/bad-antics/p2p-chatter-native/releases)

---

**Last Updated**: December 31, 2025  
**Version**: 1.0.0  
**Author**: antX / bad-antics
