# P2P Chatter Native v1.0.0 - Release Package

## Download

**Standalone Executable**: [P2PChatter.exe](P2PChatter.exe) (61.86 MB)

## Verification

**SHA256 Hash**:
```
75BD340679B3D0F27A5ED4BB4B8D17685C18FC73C28A4BA4D420E28E7641713E
```

**Verify integrity**:
```powershell
Get-FileHash P2PChatter.exe -Algorithm SHA256
```

## System Requirements

- **OS**: Windows 10/11 (64-bit)
- **RAM**: 512 MB minimum, 1 GB recommended
- **Disk**: 100 MB free space
- **Display**: 1024x768 minimum resolution
- **Dependencies**: None (.NET 8.0 runtime included)

## Quick Start

1. Download `P2PChatter.exe`
2. Double-click to run
3. Click "AUTO-GENERATE NEW USER"
4. Save your credentials (copied to clipboard)
5. Start chatting!

## First Launch

The application will create data folder at:
```
%APPDATA%\P2PChatter\
├── users.json              # Your account
└── messages\               # Conversations
    └── {conversation-id}.json
```

## Security Checklist

Before using:
- [ ] Verify SHA256 hash matches
- [ ] Run on trusted computer
- [ ] Enable encryption (green toggle)
- [ ] Enable screenshot detection
- [ ] Enable copy scrambling
- [ ] Use VPN/Tor for additional privacy (optional)

## Features Included

### Security
✅ AES-256-GCM encryption  
✅ 5-method screenshot detection  
✅ Copy text scrambling  
✅ Local storage only  
✅ Auto-generated credentials  

### Themes
✅ Matrix Green  
✅ Neon Cyberpunk  
✅ Terminal Blue  
✅ Dark Red Hacker  
✅ Violet Synthwave  

### Messaging
✅ P2P architecture (simulated)  
✅ Conversation management  
✅ Message search  
✅ Export conversations  
✅ Read/unread tracking  

### UI/UX
✅ Discord-style layout  
✅ Neon glow effects  
✅ CRT scanlines  
✅ Custom window chrome  
✅ Real-time toggles  

## Performance

- **RAM Usage**: ~50 MB
- **Startup Time**: <1 second
- **CPU (idle)**: <1%
- **Network**: Minimal (P2P only)

## Troubleshooting

### App won't start
- Run as Administrator
- Check Windows Defender exclusions
- Verify .NET 8.0 runtime (included in exe)

### Windows Defender warning
- This is normal for unsigned executables
- Click "More info" → "Run anyway"
- Or add exception in Windows Defender

### Messages not sending
- Check encryption toggle is green
- Verify conversation is active
- Restart application

## Documentation

- **README**: Complete user guide and features
- **QUICK_REFERENCE**: Keyboard shortcuts and tips
- **RELEASE_NOTES**: Full v1.0.0 changelog

## Support

- **GitHub Issues**: [Report bugs](https://github.com/bad-antics/p2p-chatter-native/issues)
- **Discussions**: [Ask questions](https://github.com/bad-antics/p2p-chatter-native/discussions)
- **Original Electron**: [p2p-chatter-desktop](https://github.com/bad-antics/p2p-chatter-desktop)

## Legal

**License**: MIT  
**Author**: antX / bad-antics  
**Date**: December 31, 2025  

**Disclaimer**: For educational purposes only. Use at your own risk.

---

**Version**: 1.0.0  
**Build Date**: December 31, 2025  
**Commit**: 5172a42  
**Platform**: Windows 10/11 (x64)
