<img src="KanaFlick/Resources/AppIcon/appicon.png" width="96" alt="Kana Flick app icon">

# Kana Flick

Kana Flick is a Japanese typing trainer for iOS and Android built with C# and .NET MAUI. It uses the Japanese flick keyboard on your phone, so the gestures you practice are the ones you use to send a message.

This mobile app inspired [KanaFlickWeb](https://github.com/dezryth/KanaFlickWeb), which you can use for free at [kanaflick.com](https://kanaflick.com).

<img src="docs/screenshots/ios-practice.png" width="280" alt="Practice on the iPhone 17 simulator showing 語彙, its reading ごい, and the definition vocabulary, glossary">

## How it works

Enable the Japanese kana keyboard on your device, then choose a session. Each prompt pairs a Japanese spelling with an English definition from a bundled collection of 8,337 entries.

- **Practice** at your own pace. Switch off katakana words in Settings to focus on hiragana.
- **Ranked** sessions challenge you to type 60 characters. Compare your speed in characters per minute (CPM) with your personal bests and see which rank you earned.

## Handling Japanese input

A correct keystroke can look like a mistake halfway through a gesture sequence. To type が, you can enter か and then add the voicing mark. Kana Flick keeps that last character editable while you finish it.

The [kana matching code](KanaFlick.Library/Classes/KanaHelper.cs) also handles mixed scripts. For a prompt like コピーする, it converts the corresponding input to katakana while leaving the hiragana ending intact.

## Explore the code

- [Mobile app](KanaFlick/) — XAML screens, view models, keyboard handling and platform integrations.
- [Shared library](KanaFlick.Library/) — kana matching, session management and speed calculations.
- [xUnit tests](KanaFlick.Testing/) — input handling, word selection, session completion and ranking.

Run the tests with the .NET 10 SDK. No simulator is needed.

```sh
dotnet test KanaFlick.Testing/KanaFlick.Testing.csproj
```

To build the app, install the .NET MAUI workloads and the SDK for your target platform. The iOS simulator command assumes an Apple silicon Mac with Xcode.

```sh
# Android
dotnet build KanaFlick/KanaFlick.csproj -f net10.0-android -c Release

# iOS Simulator
dotnet build KanaFlick/KanaFlick.csproj -f net10.0-ios -c Debug -r iossimulator-arm64
```

The public configuration uses Google AdMob sample IDs. The ad-removal purchase requires store configuration.

## Project status

I built Kana Flick with AI assistance and keep it here as a portfolio project. I have no plans for further development.
