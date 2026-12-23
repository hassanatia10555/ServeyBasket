using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;


namespace SurveyBasket.Infrastructure.Services.AuthenticationService
{
    public class HasPermissionAttribute (string permission) : AuthorizeAttribute (permission)
    {
    }
}
