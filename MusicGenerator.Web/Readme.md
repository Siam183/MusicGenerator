# 🎵 Music Generator

A full-stack ASP.NET Core web application that procedurally generates music albums, songs, reviews, album artwork, and audio previews from a deterministic seed.

The application ensures that the same seed always produces the same output while supporting multiple locales and interactive browsing.

---

## Features

* 🎼 Deterministic song generation based on a user-provided seed
* 🌍 Localization support (English and German)
* 🎤 Random artist, album, genre, and song title generation
* ❤️ Configurable average likes
* 🖼️ Procedurally generated album covers
* 🎵 Procedurally generated music previews
* 📖 Random album reviews
* 📋 Table and Gallery views
* 📄 Pagination with infinite scrolling
* ▶️ Audio playback for generated music previews
* ⚡ Responsive user interface

---

## Technologies Used

### Backend

* ASP.NET Core 8
* C#
* Bogus
* DryWetMIDI
* MeltySynth
* NAudio
* SkiaSharp

### Frontend

* HTML5
* CSS3
* JavaScript
* Bootstrap

---

## Project Structure

```text
MusicGenerator/
│
├── MusicGenerator.Web/
│   ├── Controllers/
│   ├── Helpers/
│   ├── Models/
│   ├── Services/
│   ├── Views/
│   ├── wwwroot/
│   └── Assets/
│
└── MusicGenerator.sln
```

---

## Requirements

* .NET 8 SDK
* Visual Studio 2022 or Visual Studio Code
* Git

---

## Installation

Clone the repository:

```bash
git clone https://github.com/Siam183/MusicGenerator.git
```

Navigate to the project:

```bash
cd MusicGenerator
```

Restore dependencies:

```bash
dotnet restore
```

Build the project:

```bash
dotnet build
```

Run the application:

```bash
dotnet run --project MusicGenerator.Web
```

Open your browser:

```
https://localhost:5001
```

or

```
http://localhost:5000
```

(depending on your launch profile)

---

## How It Works

The application uses a deterministic random seed to generate:

* Song titles
* Artists
* Albums
* Genres
* Album covers
* Reviews
* MIDI compositions
* WAV audio previews

Changing the seed creates a completely different music collection, while using the same seed always reproduces identical results.

---

## Supported Locales

* 🇺🇸 English
* 🇩🇪 German

---

## Future Improvements

* Additional languages
* More music styles and instruments
* User playlists
* Download generated music
* More cover artwork styles

---

## Author

Siam Al Qureshi

---

## License

This project was developed for educational purposes.
