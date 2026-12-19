namespace StoryTeller.Services.Story
{
    internal sealed class ChunkService : IChunkService
    {
        private const int ChunkSize = 1000;
        private const int OverlapSize = 150;

        public IReadOnlyList<StoryTextChunk> Split(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return [];
            }

            var chunks = new List<StoryTextChunk>();
            var start = 0;
            while (start < text.Length)
            {
                var end = Math.Min(start + ChunkSize, text.Length);
                if (end < text.Length)
                {
                    var preferredBreak = text.LastIndexOfAny([' ', '\n', '\r', '\t'], end - 1, end - start);
                    if (preferredBreak > start + ChunkSize * 3 / 4)
                    {
                        end = preferredBreak + 1;
                    }
                }

                chunks.Add(new StoryTextChunk(start, text[start..end]));
                if (end == text.Length)
                {
                    break;
                }

                start = Math.Max(start + 1, end - OverlapSize);
            }

            return chunks;
        }
    }
}
