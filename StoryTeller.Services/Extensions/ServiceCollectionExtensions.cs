using Microsoft.Extensions.DependencyInjection;
using StoryTeller.Llm.Embedding;
using StoryTeller.Services.Family;
using StoryTeller.Services.Character;
using StoryTeller.Services.Story;

namespace StoryTeller.Extensions
{
    public static partial class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IChildService, ChildService>();
            services.AddScoped<ICharacterService, CharacterService>();
            
            services.AddScoped<IStoryService, StoryService>();
            services.AddScoped<IStoryChatService, StoryChatService>();
            services.AddSingleton<IChunkService, ChunkService>();

            return services;
        }
    }
}
