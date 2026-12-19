using Anthropic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StoryTeller.Models.Config;
using StoryTeller.Services.LLMChat;
using StoryTeller.Services.Family;
using StoryTeller.Services.Character;
using StoryTeller.Services.Story;
using StoryTeller.Services.Embedding;

namespace StoryTeller.Extensions
{
    public static partial class ServiceCollectionExtensions
    {
        public static IServiceCollection AddLlmServices(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<LLMConfig>(config.GetSection("LLM"));

            services.AddSingleton(sp =>
            {
                var opts = sp.GetRequiredService<IOptions<LLMConfig>>().Value;

                return new AnthropicClient
                {
                    BaseUrl = opts.BaseUrl,
                    ApiKey = opts.ApiKey
                };
            });

            services.AddScoped<ILLMChatService, LLMChatService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IChildService, ChildService>();
            services.AddScoped<ICharacterService, CharacterService>();
            services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>();
            services.AddScoped<IStoryService, StoryService>();
            services.AddScoped<IStoryChatService, StoryChatService>();
            services.AddSingleton<IChunkService, ChunkService>();

            return services;
        }
    }
}
