using SurveyBasket.Application.Contracts.TemplateModels;
using SurveyBasket.Infrastructure.Services.EmailService.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.Infrastructure.Services.EmailService.PasswordResetEmail
{
    public class PasswordResetEmailMessageBodyBuilder
        : EmailMessageBodyBuilder<PasswordResetEmailTemplateModel>
    {
        protected override string TemplateName => "PasswordResetEmail";
    }
}
