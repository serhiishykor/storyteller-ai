using System;
using System.Collections.Generic;
using System.Text;

namespace StoryTeller.Services.LLMChat
{
    public interface ILLMChatService
    {
        IAsyncEnumerable<string> StreamAsync(Guid conversationId, string prompt, string? systemPrompt = null, CancellationToken cancellationToken = default);
    }
}
