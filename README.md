<div align="center">

# Mauve 🌙

**Nine draggable widgets for Windows 11, with a little pixel art after dark.**

[Quick start](#quick-start) · [Make it yours](#make-it-yours) · [4K wallpaper](Pocket%20Moon%20XP%204K.png)

![Mauve desktop with a moonlit clock, Spotify controls, calendar, system rings, to-do list, weather, network, screen time, GitHub and LeetCode alongside a pixel-art handheld](Pocket%20Moon%20layout.png)

</div>

Mauve brings music controls, coding activity and everyday tools to your Windows 11 desktop. Arrange the nine cards independently while they share a single C# process. The moon, hearts and XP bar are part of the static Pocket Moon wallpaper.

## Quick start

Build on **64-bit Windows 11** with PowerShell. The build script uses the .NET Framework compiler, WPF and Windows Runtime metadata installed on Windows. Spotify is optional.

```powershell
git clone https://github.com/soumilibag/DesktopWidgets.git
cd DesktopWidgets
.\build.ps1
.\MauveDesktop.exe
```

You can also [download the source ZIP](https://github.com/soumilibag/DesktopWidgets/archive/refs/heads/main.zip), extract it and run the last two commands from the extracted folder.

Drag a card by its background. Mauve remembers its position. Right-click a card to **Show all widgets**, **Reset layout**, **Refresh data** or **Exit Mauve**. If the desktop looks empty, launch the executable again to bring the running widgets back.

## On the desktop

| Widget | What you can do |
| --- | --- |
| 🌙 Clock + Spotify | See the time and greeting alongside album art, track and artist. Start a song in the Spotify desktop app to enable previous, play/pause and next. |
| 📅 Calendar | Browse months with the arrows. Click the month name to return to today. |
| 🖥️ System | Check CPU, RAM, disk and battery. Click the RAM ring for the five biggest memory users and a Task Manager shortcut. |
| ✅ To-Do | Type a task, press Enter, then tick it off or remove it with ×. |
| 🌤️ Weather | See local temperature, conditions and humidity from [Open-Meteo](https://open-meteo.com/). |
| ↕️ Network | Watch current download and upload speeds. |
| ⏱️ Screen time | Estimate active time today while Mauve runs. Tracking pauses after a minute without input. |
| 🟩 GitHub | See a contribution grid, today's count and the current year's total. |
| 📊 LeetCode | Track total solves and distinct accepted problems over seven days. A plus marks partial history and a dash marks missing data. |

**Clear RAM** trims only Mauve's own working set. Windows may reload those pages later. It leaves other apps alone.

## Make it yours

The preview uses the original author's profile and sample tasks. The defaults are in the source. Edit them before building, or exit Mauve and rebuild after making changes.

| Change | Where to edit |
| --- | --- |
| Greeting | Replace `Soumili` in the clock greeting in [Mauve.cs](Mauve.cs). |
| GitHub | Update the username in the GitHub contributions URL in [Mauve.cs](Mauve.cs) and the display name in [Mauve.xaml](Mauve.xaml). |
| LeetCode | Update the LeetCode profile URL and both usernames in the GraphQL query in [Mauve.cs](Mauve.cs). |
| Weather | Update latitude, longitude and the URL-encoded time zone in [Mauve.cs](Mauve.cs). Change the city name and tooltip in [Mauve.xaml](Mauve.xaml). |
| Colours and layout | Edit the brushes, dimensions and positions in [Mauve.xaml](Mauve.xaml). Use **Reset layout** to see new default positions. |

### Start at sign-in

Press **Win + R**, enter `shell:startup` and put a shortcut to `MauveDesktop.exe` in that folder. Keep the executable in a stable location. Remove the shortcut to stop automatic launches. Building the project alone does not change your startup settings.

### Pocket Moon

[Download the 3840 × 2160 wallpaper](Pocket%20Moon%20XP%204K.png) and set it as your desktop background. The artwork leaves room for widgets on the left and shortcuts on the right.

To redraw the pixel art, run `python -m pip install Pillow` and then `python pocket_moon.py` from the project folder. Python is only needed to regenerate the artwork.

## Data and troubleshooting

- Mauve keeps tasks, positions, daily screen time, recent accepted problems and a startup log in `%LOCALAPPDATA%\MauveWidgets`. Exit the app before clearing that folder.
- Weather, GitHub and LeetCode refresh about every 15 minutes. These widgets use public endpoints, which can change or limit requests. Right-click and choose **Refresh data** to retry.
- [Spotify.cs](Spotify.cs) uses the Windows media session. It does not need a Spotify API key. Controls stay dim when Spotify has no active track.
- Run `.\MauveDesktop.exe --test | Out-String` for the built-in checks. The tests use temporary layout data.
