using Anthropic;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StoryTeller.Llm.Embedding;
using StoryTeller.Llm.Infrastructure;
using StoryTeller.Models.Config;

namespace StoryTeller.Extensions
{
    public static partial class ServiceCollectionExtensions
    {
        public static IServiceCollection AddLlmServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddOptions<LLMConfig>().Bind(config.GetSection("LLM"));

            services.AddSingleton(sp =>
            {
                var opts = sp.GetRequiredService<IOptions<LLMConfig>>().Value;

                return new AnthropicClient
                {
                    BaseUrl = opts.BaseUrl,
                    ApiKey = opts.ApiKey
                };
            });

            services.AddScoped<ILlmClient, LLMClient>();
            services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>();

            return services;
        }
    }
}
