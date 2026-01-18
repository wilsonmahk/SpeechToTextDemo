# Azure AI Demo Console App

This is a **.NET console application** demonstrating core Azure AI services:

- **Speech-to-Text** (microphone and WAV file)
- **Text-to-Speech**
- **Image-to-Text OCR** (Document Intelligence)
- **Speech Translation** (e.g., Chinese → English)

It is designed for tech demos, proof-of-concepts, or learning Azure AI SDKs.

---

## 🛠 Features

| Option | Description |
|--------|-------------|
| 1 | Speech-to-Text using microphone input |
| 2 | Speech-to-Text from WAV files |
| 3 | Text-to-Speech (save to WAV or play) |
| 4 | Image-to-Text (OCR) using Azure Document Intelligence |
| 5 | Speech Translation (live voice translation) |
| 6 | Exit the app |

---

## ⚙️ Setup Instructions

### 1. Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Azure subscriptions for:
  - **Speech Service** (for TTS/STT/Translation)
  - **Document Intelligence** (for OCR)
- NuGet packages (installed automatically or via CLI):

```bash
dotnet add package Microsoft.CognitiveServices.Speech
dotnet add package Azure.AI.DocumentIntelligence
dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package Microsoft.Extensions.Configuration.FileExtensions
