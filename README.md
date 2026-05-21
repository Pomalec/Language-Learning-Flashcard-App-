# Academic Context
This project was developed as assessed coursework for the Mobile Computing module (6G6Z0014) at Manchester Metropolitan University in 2025/26. All code in this repository was written by me as part of the assessment.
# Language Learning Flashcards

A .NET MAUI application for creating and studying language flashcards, built for Android and Windows.

## Features

- AI Image Classification : Photos are analysed by the Hugging Face ViT model to suggest a word 
- GPS Location Tagging : Each flashcard records where it was created; shown on an inline map during study
- Text-to-Speech : Words are spoken aloud automatically during study sessions
- Audio Recording : Record your own pronunciation and play it back from the flashcard list
- Shake to Reveal : Shake your phone during study to reveal the translation
- Swipe Gestures : Swipe right to mark correct, swipe left to mark incorrect
- TTS & Audio on Study Card : Speak and Play Audio buttons available directly on each study card
- Adaptive Tablet Layout : Two-column landscape layout on wide screens keeps controls always visible
- Search & Filter : Live search bar filters flashcards by word or translation
- Dark / High Contrast / Reduced Motion : Full accessibility theme support
- Scalable Text : Font size adjustable from Small to Extra Large 
- WCAG 2.1 Accessibility : SemanticProperties on all interactive elements, touch targets ≥ 44 pt, heading-level navigation for screen readers


## Requirements

- Visual Studio 2022 (17.8+) with .NET MAUI workload installed
- .NET 9.0 SDK
- Android 7.0+ emulator or device (API 24+), or Windows 10+


## How to Run

1. Clone the repository:
   ```
   git clone <repo-url>
   ```

2. Copy the secrets template and add your Hugging Face token:
   ```
   cp Secrets.template.txt assessment2526/Secrets.cs
   ```
   Edit `Secrets.cs` and replace `YOUR_TOKEN_HERE` with a free [Hugging Face read token](https://huggingface.co/settings/tokens).
   The app works without a token — AI suggestions are simply skipped.

3. Open `assessment2526.sln` in Visual Studio 2022.

4. Select your target platform (Android Emulator or Windows Machine) from the toolbar.

5. Press **F5** to build and run.


## User Guide

### Adding Flashcards

1. Open the **Flashcards** tab and tap **Add New Flashcard**.
2. Optionally tap **Take Photo** — the AI will suggest a word based on the image.
3. Type or confirm the word and its translation.
4. Add an optional example sentence.
5. Tap the microphone button to record a pronunciation.
6. Tap **Save**. Your location is tagged automatically if Location Tagging is on.

### Managing Flashcards

- **Search** : Type in the search bar to filter cards by word or translation.
- **Speak** : Tap the **Speak** button to hear the word read aloud.
- **Play Audio** : Tap **Play Audio** to hear your recorded pronunciation.
- **Edit** : Tap **Edit** to update a card.
- **Delete** : Swipe a card left to reveal the **Delete** button.

### Study Mode

- Tap **Reveal Translation** or **shake your phone** to reveal the answer.
- Tap **Correct** or **Incorrect** to record your result and advance.
- **Swipe right** to mark correct and advance.
- **Swipe left** to mark incorrect and advance.
- Tap **Speak** to hear the word read aloud on the current card.
- Tap **Play Audio** (shown when a recording exists) to hear your pronunciation.
- A map shows where you were when you created the card (requires Location Tagging).
- Your accuracy score is shown at the top.
- On tablets or in landscape orientation, the card and controls appear side-by-side.

### Settings

- Font Size : Drag the slider: Small / Medium / Large / Extra Large 
- Dark Mode : Switch between light and dark themes 
- High Contrast : Increases colour contrast (WCAG 1.4.3) 
- Reduced Motion : Disables card animations (WCAG 2.3.3) 
- Location Tagging : Saves GPS coordinates with new flashcards 
- Inline Map : Shows the map inside the Study tab instead of a separate page.
- Image Classification : Sends photos to AI for word suggestions 
- Text-to-Speech : Reads words aloud automatically in study sessions 


## Accessibility

This app follows **WCAG 2.1** guidelines for mobile applications:

- **1.3.1 / 4.1.2** : All interactive elements have `SemanticProperties.Description` and `SemanticProperties.Hint` for screen readers; page and section titles carry `SemanticProperties.HeadingLevel` (Level 1 / Level 2) so TalkBack users can jump between sections with a heading-navigation gesture.
- **1.3.4** : Study page adapts to portrait and landscape orientations with a two-column layout on wide screens.
- **1.4.3** : High Contrast mode meets minimum contrast ratio requirements.
- **1.4.4** : Text size is user-adjustable from Small to Extra Large.
- **2.3.3** : Reduced Motion disables card animations.
- **2.5.5** : All touch targets meet the 44 × 44 pt minimum.

---

## Project Structure

```
assessment2526/
├── Models/          # Flashcard and AppSettings data models
├── Services/        # Database, translation, image classifier, photo capture
├── ViewModels/      # MVVM view models (CommunityToolkit.Mvvm)
├── Views/           # XAML pages and code-behind
├── Helpers/         # ThemeHelper for runtime theme switching
└── Platforms/       # Android-specific implementations
```


## Potential Future Features

- **Spaced repetition algorithm** : weight card order by accuracy score so weaker cards appear more frequently
- **Cloud sync** : back up flashcard decks to a remote database so they survive device changes
- **Multiple language decks** : organise flashcards into named decks (e.g. Spanish, French) with per-deck progress tracking
- **Offline translation API** : replace the dependency on internet for word suggestions with an on-device model
- **Export / import** : share decks between users or restore from backup via JSON or CSV file
- **Push notifications** : daily study reminders with a configurable schedule


