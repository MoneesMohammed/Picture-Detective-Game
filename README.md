# Picture Detective 🕵️

Picture Detective is a two-player multiplayer guessing game built with **C# WinForms**.

Players connect directly using **TCP (TcpListener / TcpClient)** and try to guess the hidden picture assigned to them by asking Yes/No questions over voice chat (Discord, etc.).

## Features

- 🎮 Host / Join system
- 🌐 TCP Networking
- 🔄 Real-time Lobby Synchronization
- 🖼️ Random Image Selection
- 👥 Two-player Multiplayer
- 🎨 Custom Detective UI
- ⚡ Async Networking

## Technologies

- C#
- .NET WinForms
- TCP (TcpListener / TcpClient)
- Async / Await

## How to Play

1. One player creates a Host.
2. The second player joins using the Host IP.
3. Both players receive random images.
4. Players ask Yes/No questions through voice chat.
5. Press **Reveal** to see both images.
6. Continue playing the next round.

## Screenshots

*(Add screenshots here later.)*

## Future Improvements

- More Categories
- Better Game Synchronization
- Sound Effects
- Online Matchmaking
