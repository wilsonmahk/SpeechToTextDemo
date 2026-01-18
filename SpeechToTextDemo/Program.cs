using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.CognitiveServices.Speech.Translation;
using Azure;
using Azure.AI.DocumentIntelligence;
using Microsoft.Extensions.Configuration;

namespace SpeechToTextDemo
{
    internal class Program
    {
        /****
         *     document intelligence ~500 pages per month free
         *     speech to text ~5 hours per month free 
         */

        static IConfiguration _config;
        static string SpeechKey;
        static string SpeechRegion;
        static string DocEndpoint;
        static string DocKey;
        static string SampleFolder;
        static async Task Main()
        {
            _config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

            // Read values
            SpeechKey = _config["AzureSpeech:Key"];
            SpeechRegion = _config["AzureSpeech:Region"];
            DocEndpoint = _config["DocumentIntelligence:Endpoint"];
            DocKey = _config["DocumentIntelligence:Key"];
            SampleFolder = _config["Others:SampleFolder"];

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Azure AI Service Demo Menu ===");
                Console.WriteLine("1. Speech to Text (Microphone)");
                Console.WriteLine("2. WAV File to Text");
                Console.WriteLine("3. Text to Speech ");

                Console.WriteLine("4. Image to Text (OCR)");
                Console.WriteLine("5. Translation");

                Console.WriteLine("6. Exit");
                Console.Write("Select an option (1-6): ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await SpeechToTextMicDemo();
                        break;
                    case "2":
                        await WavToTextDemo();
                        break;
                    case "3":
                        await TextToSpeechDemo();
                        break;
                    case "4":
                        await ImageToTextDemo();
                        break;
                    case "5":
                        await TranslationDemo();
                        break;
                    case "6":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Press any key to try again.");
                        Console.ReadKey();
                        break;
                }

                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey();
            }
        }

        private static async Task TranslationDemo()
        {
            var config = SpeechTranslationConfig.FromSubscription(
            SpeechKey,
            SpeechRegion);

            // Source language: Chinese (Mandarin)
            config.SpeechRecognitionLanguage = "zh-CN";

            // Target language: English
            config.AddTargetLanguage("en");
            using var recognizer = new TranslationRecognizer(config);

            Console.WriteLine("🎤 请说中文 (Speak Chinese now)...");
            var result = await recognizer.RecognizeOnceAsync();

            if (result.Reason == ResultReason.TranslatedSpeech)
            {
                Console.WriteLine($"🈶 Chinese (recognized): {result.Text}");
                Console.WriteLine($"🇺🇸 English (translated): {result.Translations["en"]}");
            }
            else
            {
                Console.WriteLine($"❌ Translation failed: {result.Reason}");
            }

        }

        private static async Task TextToSpeechDemo()
        {
            var config = SpeechConfig.FromSubscription(
            SpeechKey,
            SpeechRegion);

            //  Choose a voice
            config.SpeechSynthesisVoiceName = "en-US-AriaNeural";
 
            // Specify output WAV file
            string outputFile = string.Format(@"{0}output_{1}.wav", SampleFolder,  DateTime.Now.ToString("yyyyMMddHHmmss"));
            using var audioConfig = AudioConfig.FromWavFileOutput(outputFile);

            // Create SpeechSynthesizer with WAV output
            using var synthesizer = new SpeechSynthesizer(config, audioConfig);

            Console.WriteLine("Enter text to synthesize:");
            string text = Console.ReadLine();

            // Synthesize text to WAV
            var result = await synthesizer.SpeakTextAsync(text);

            if (result.Reason == ResultReason.SynthesizingAudioCompleted)
                Console.WriteLine($"✅ Speech saved to {outputFile}");
            else
                Console.WriteLine($"❌ Speech synthesis failed: {result.Reason}");
        }

        private static async Task ImageToTextDemo()
        {
            var client = new DocumentIntelligenceClient(
                new Uri(DocEndpoint),
                new AzureKeyCredential(DocKey)
            );

            // Analyze image or PDF
            using var stream = File.OpenRead(string.Format(@"{0}OCRSample.jpg", SampleFolder));
            var operation = await client.AnalyzeDocumentAsync(
                Azure.WaitUntil.Completed,
                "prebuilt-read",
                BinaryData.FromStream(stream)
            );
            var result = operation.Value;

            foreach (var page in result.Pages)
                foreach (var line in page.Lines)
                    Console.WriteLine(line.Content);
        }

        private static async Task WavToTextDemo()
        {
            var config = SpeechConfig.FromSubscription(
            SpeechKey,
            SpeechRegion);

            using var audioConfig = AudioConfig.FromWavFileInput(string.Format(@"{0}Recording0001.wav", SampleFolder));
            using var recognizer = new SpeechRecognizer(config, audioConfig);

            //Console.WriteLine("🎤 Speak now...");
            Console.WriteLine("🎵 Transcribing WAV file...");
            var result = await recognizer.RecognizeOnceAsync();

            if (result.Reason == ResultReason.RecognizedSpeech)
                Console.WriteLine($"📝 Text: {result.Text}");
            else
                Console.WriteLine("❌ Speech not recognized");
            
        }

        private static async Task SpeechToTextMicDemo()
        {
            var config = SpeechConfig.FromSubscription(
             SpeechKey,
            SpeechRegion);

            using var recognizer = new SpeechRecognizer(config);

            Console.WriteLine("🎤 Speak now (press Ctrl+C to stop)...");

            recognizer.Recognized += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Result.Text))
                    Console.WriteLine($"📝 Recognized: {e.Result.Text}");
            };

            recognizer.Canceled += (s, e) =>
            {
                Console.WriteLine($"❌ Recognition canceled: {e.Reason}");
            };

            recognizer.SessionStarted += (s, e) => Console.WriteLine("Session started");
            recognizer.SessionStopped += (s, e) => Console.WriteLine("Session stopped");

            await recognizer.StartContinuousRecognitionAsync();

            Console.WriteLine("Press any key to stop...");
            Console.ReadKey();

            await recognizer.StopContinuousRecognitionAsync();
        } 
    }
}
