using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.Infrastructure.Services.AuthenticationService
{
    internal class PermissionRequirement(string permission) : IAuthorizationRequirement 
    {
        public string Permission { get; } = permission;
    }
}
