using Microsoft.Extensions.DependencyInjection;
using StoryTeller.Llm.Embedding;
using StoryTeller.Services.Family;
using StoryTeller.Services.Character;
using StoryTeller.Services.Story;
using StoryTeller.Services.Tools.Story;
using StoryTeller.Llm.Tools;
using StoryTeller.Services.Security;

namespace StoryTeller.Extensions
{
    public static partial class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IChildService, ChildService>();
            services.AddScoped<ICharacterService, CharacterService>();
            
            services.AddScoped<StoryDraftContext>();
            services.AddScoped<ITool, FindStoryByDateTool>();
            services.AddScoped<ITool, FindStoryByQueryTool>();
            services.AddScoped<ITool, ContinueStoryTool>();
            services.AddScoped<ITool, AddStoryCharacterTool>();
            services.AddScoped<IStoryService, StoryService>();
            services.AddScoped<IStoryChatService, StoryChatService>();
            services.AddSingleton<IChunkService, ChunkService>();

            return services;
        }
    }
}
