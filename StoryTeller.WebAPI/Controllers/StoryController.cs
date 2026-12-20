using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoryTeller.Models.Chat;
using StoryTeller.Models.Story;
using StoryTeller.Llm.Client;
using StoryTeller.Services.Story;
using StoryTeller.Services.Tools.Story;

namespace StoryTeller.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/stories")]
    public class StoryController(IStoryService storyService, ILlmClient chatService, IStoryChatService storyChatService, StoryDraftContext draftContext) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<StoryResponse>>> GetStories(CancellationToken cancellationToken)
        {
            var stories = await storyService.GetByOwnerIdAsync(GetUserId(), cancellationToken);
            return Ok(stories.Select(ToResponse).ToList());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<StoryResponse>> GetStory(Guid id, CancellationToken cancellationToken)
        {
            try { return Ok(ToResponse(await storyService.GetByIdAsync(GetUserId(), id, cancellationToken))); }
            catch (KeyNotFoundException) { return NotFound(); }
        }

        [HttpPost]
        public async Task<ActionResult<StoryResponse>> CreateStory(StoryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var story = await storyService.CreateAsync(GetUserId(), request.ChildId, request.CharacterIds, request.Name, request.Description, request.Content, cancellationToken);
                return CreatedAtAction(nameof(GetStory), new { id = story.Id }, ToResponse(story));
            }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<StoryResponse>> UpdateStory(Guid id, StoryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var story = await storyService.UpdateAsync(GetUserId(), id, request.ChildId, request.CharacterIds, request.Name, request.Description, request.Content, cancellationToken);
                return Ok(ToResponse(story));
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost("chat/stream")]
        public async Task<IActionResult> StreamChatAsync([FromBody] ChatRequest request, CancellationToken cancellationToken)
        {
            Response.ContentType = "text/event-stream";
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("X-Accel-Buffering", "no");

            await foreach (var chunk in chatService.StreamAsync(
                request.ConversationId, request.Prompt, cancellationToken: cancellationToken))
            {
                await WriteEventAsync(chunk, cancellationToken);
            }

            await WriteDoneAsync(cancellationToken);
            return new EmptyResult();
        }

        [HttpPost("{conversationId:guid}/stream")]
        public async Task<IActionResult> StreamStoryAsync(
            Guid conversationId,
            [FromBody] StoryChatRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                Response.ContentType = "text/event-stream";
                Response.Headers.Append("Cache-Control", "no-cache");
                Response.Headers.Append("X-Accel-Buffering", "no");

                var assistantResponse = new System.Text.StringBuilder();
                await foreach (var chunk in storyChatService.StreamAsync(
                    GetUserId(), conversationId, request.ChildId, request.CharacterIds,
                    request.StoryTitle, request.Request, request.StoryId, cancellationToken))
                {
                    assistantResponse.Append(chunk);
                }

                foreach (var toolMessage in draftContext.ToolMessages)
                {
                    await WriteChatMessageAsync("tool", toolMessage, cancellationToken);
                }

                if (assistantResponse.Length > 0)
                {
                    if (draftContext.ResponseIsDraft)
                    {
                        await WriteEventAsync(assistantResponse.ToString(), cancellationToken);
                    }
                    else
                    {
                        await WriteChatMessageAsync("assistant", assistantResponse.ToString(), cancellationToken);
                    }
                }

                await WriteDraftAsync(draftContext.GetMetadata(), cancellationToken);
                await WriteDoneAsync(cancellationToken);
                return new EmptyResult();
            }
            catch (KeyNotFoundException ex)
            {
                Response.Clear();
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                Response.Clear();
                return BadRequest(new { message = ex.Message });
            }
        }

        private async Task WriteEventAsync(string chunk, CancellationToken cancellationToken)
        {
            foreach (var line in chunk.Split('\n'))
            {
                await Response.WriteAsync($"data: {line}\n", cancellationToken);
            }

            await Response.WriteAsync("\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }

        private async Task WriteChatMessageAsync(string eventName, string message, CancellationToken cancellationToken)
        {
            var payload = System.Text.Json.JsonSerializer.Serialize(message);
            await Response.WriteAsync($"event: {eventName}\ndata: {payload}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }

        private async Task WriteDraftAsync(StoryDraftMetadata metadata, CancellationToken cancellationToken)
        {
            var payload = System.Text.Json.JsonSerializer.Serialize(metadata, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
            await Response.WriteAsync($"event: draft\ndata: {payload}\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }

        private async Task WriteDoneAsync(CancellationToken cancellationToken)
        {
            await Response.WriteAsync("event: done\n\n", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        private static StoryResponse ToResponse(Models.Entities.Story.Story story) => new(story.Id, story.ChildId, story.CharacterIds, story.Name, story.Description, story.GetContent(), story.CreatedAtUtc, story.UpdatedAtUtc);
    }
}
