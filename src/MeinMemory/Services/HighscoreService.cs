using Microsoft.JSInterop;
using System.Text.Json;

namespace MeinMemory.Services
{
    public class HighscoreItem
    {
        public string PlayerName { get; set; } = "Unbekannt";
        public int Moves { get; set; }
        public System.DateTime Date { get; set; }
    }

    public class HighscoreService
    {
        private readonly IJSRuntime js;
        private const string StorageKey = "meinmemory-highscores";

        public HighscoreService(IJSRuntime js)
        {
            this.js = js;
        }

        public async Task<List<HighscoreItem>> GetHighscores()
        {
            try
            {
                var json = await js.InvokeAsync<string>("localStorage.getItem", StorageKey);
                if (string.IsNullOrWhiteSpace(json)) return new List<HighscoreItem>();
                return JsonSerializer.Deserialize<List<HighscoreItem>>(json) ?? new List<HighscoreItem>();
            }
            catch
            {
                return new List<HighscoreItem>();
            }
        }

        public async Task AddHighscore(HighscoreItem item)
        {
            var existing = await GetHighscores();
            existing.Add(item);
            var json = JsonSerializer.Serialize(existing);
            await js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
        }

        public async Task ClearHighscores()
        {
            await js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
        }
    }
}
