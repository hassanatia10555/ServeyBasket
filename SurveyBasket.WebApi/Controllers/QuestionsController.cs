using SurveyBasket.Domain.Constants;
using SurveyBasket.Infrastructure.Services.AuthenticationService;

namespace SurveyBasket.WebApi.Controllers;

[Route("api/polls/{pollId}/questions")]
[ApiController]
[Authorize]
public class QuestionsController(IQuestionService questionService) : ControllerBase
{
    private readonly IQuestionService _questionService = questionService;

    [HttpGet("{questionId}")]
    [HasPermission(Permissions.Questions_Read)]
    public async Task<IActionResult> Get([FromRoute]string pollId, [FromRoute]string questionId, CancellationToken cancellationToken)
    {
        var result = await _questionService.GetQuestionAsync(pollId, questionId, cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }
    [HttpGet]
    [HasPermission(Permissions.Questions_Read)]
    public async Task<IActionResult> GetAll([FromRoute]string pollId, CancellationToken cancellationToken)
    {
        var result = await _questionService.ListQuestionsAsync(pollId, cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.ToProblem();
    }
    [HttpPost]
    [HasPermission(Permissions.Questions_Create)]
    public async Task<IActionResult> Create([FromRoute]string pollId,[FromBody] QuestionRequest request, CancellationToken cancellationToken)
    {
        var result = await _questionService.CreateQuestionAsync(pollId, request, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(Get), new {  pollId, questionId = result.Value.Id }, result.Value)
            : result.ToProblem();
    }
    [HttpPut("{questionId}")]
    [HasPermission(Permissions.Questions_Update)]
    public async Task<IActionResult> Update([FromRoute]string pollId, [FromRoute]string questionId, [FromBody] QuestionRequest request, CancellationToken cancellationToken)
    {
        var result = await _questionService.UpdateQuestionAsync(pollId, questionId, request, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }
    [HttpDelete("{questionId}")]
    [HasPermission(Permissions.Questions_Delete)]
    public async Task<IActionResult> Delete([FromRoute]string pollId, [FromRoute]string questionId, CancellationToken cancellationToken)
    {
        var result = await _questionService.DeleteQuestionAsync(pollId, questionId, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }
    [HttpPut("{questionId}/ToggleActive")]
    [HasPermission(Permissions.Questions_Update)]
    public async Task<IActionResult> ToggleActiveStatus([FromRoute]string pollId, [FromRoute]string questionId, CancellationToken cancellationToken)
    {
        var result = await _questionService.ToggleActiveStatusAsync(pollId, questionId, cancellationToken);
        return result.IsSuccess
            ? NoContent()
            : result.ToProblem();
    }
}
