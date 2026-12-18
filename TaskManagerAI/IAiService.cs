namespace TaskManagerAI
{
    public interface IAiService
    {
        Task<List<string>> AltGorevUretAsync(string baslik, string aciklama);
    }
}