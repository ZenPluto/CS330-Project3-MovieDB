using Azure.AI.OpenAI;
using OpenAI.Chat;
using VaderSharp2;
using Spring2026_Project3_bkstallworth.ViewModels;

namespace Spring2026_Project3_bkstallworth.Services
{
    public class AiReviewService
    {
        private readonly AzureOpenAIClient _client;
        private readonly SentimentIntensityAnalyzer _vader = new();
        private const string Model = "gpt-4.1-mini";

        public AiReviewService(AzureOpenAIClient client)
        {
            _client = client;
        }

        public async Task<List<SentimentItem>> GetMovieReviewsAsync(string title, string genre, int year)
        {
            var chat = _client.GetChatClient(Model);
            var prompt =
                $"Write exactly 5 short movie reviews for \"{title}\" ({year}, {genre}). " +
                "Vary the tone — some positive, some negative, some neutral. " +
                "Number them 1 through 5, one per line, no extra commentary.\n" +
                "Format:\n1. <review>\n2. <review>\n3. <review>\n4. <review>\n5. <review>";

            var result = await chat.CompleteChatAsync(new UserChatMessage(prompt));
            return ParseAndScore(result.Value.Content[0].Text, 5);
        }

        public async Task<List<SentimentItem>> GetActorTweetsAsync(string name)
        {
            var chat = _client.GetChatClient(Model);
            var prompt =
                $"Write exactly 10 short tweets (under 280 chars each) about the actor \"{name}\" " +
                "as if posted on Twitter/X. Vary the tone. " +
                "Number them 1 through 10, one per line, no extra commentary.\n" +
                "Format:\n1. <tweet>\n2. <tweet>\n...";

            var result = await chat.CompleteChatAsync(new UserChatMessage(prompt));
            return ParseAndScore(result.Value.Content[0].Text, 10);
        }

        private List<SentimentItem> ParseAndScore(string raw, int max)
        {
            var items = new List<SentimentItem>();
            foreach (var line in raw.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var t = line.Trim();
                var dot = t.IndexOf('.');
                if (dot < 1 || dot > 3) continue;
                if (!int.TryParse(t[..dot], out _)) continue;

                var text = t[(dot + 1)..].Trim();
                if (string.IsNullOrWhiteSpace(text)) continue;

                var scores = _vader.PolarityScores(text);
                var c = scores.Compound;
                items.Add(new SentimentItem
                {
                    Text = text,
                    Score = c,
                    Sentiment = c >= 0.05 ? "positive" : c <= -0.05 ? "negative" : "neutral"
                });

                if (items.Count >= max) break;
            }
            return items;
        }

        public (string label, string cls, double score) Average(List<SentimentItem> items)
        {
            if (items.Count == 0) return ("Neutral", "neutral", 0);
            var avg = items.Average(i => i.Score);
            var label = avg >= 0.05 ? "Positive" : avg <= -0.05 ? "Negative" : "Neutral";
            return (label, label.ToLower(), avg);
        }
    }
}