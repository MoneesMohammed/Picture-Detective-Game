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

### Main Menu
![alt text for the image](Screenshots/Screenshot_1.png)

### Game
<table>
  <tr>
    <td><img src="Screenshots/Screenshot_2.png" width="300"/></td>
    <td><img src="Screenshots/Screenshot_3.png" width="300"/></td>
    <td><img src="Screenshots/Screenshot_4.png" width="300"/></td>
    <td><img src="Screenshots/Screenshot_5.png" width="300"/></td>
    <td><img src="Screenshots/Screenshot_6.png" width="300"/></td>
  </tr>
</table>


## Future Improvements

- More Categories
- Better Game Synchronization
- Sound Effects
- Online Matchmaking

## Requirements

To play online, both players must be connected to the same network.

You can connect by:

- Local Network (LAN)
- Radmin VPN (Recommended)

## How to Play

1. Install Radmin VPN.
2. Join the same Radmin VPN network.
3. One player clicks **Create Host**.
4. Share the displayed IP address with your friend.
5. The second player enters the Host IP and clicks **Join**.
6. Enjoy the game!
