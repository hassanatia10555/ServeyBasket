using SurveyBasket.Application.Contracts.TemplateModels;
using SurveyBasket.Infrastructure.Services.EmailService.Abstractions;

namespace SurveyBasket.Infrastructure.Services.EmailService.NewPollEmail
{
    public class NewPollEmailMessageBodyBuilder :
        EmailMessageBodyBuilder<NewPollEmailTemplateModel>
    {
        protected override string TemplateName => "NewPollEmail";
    }
}
