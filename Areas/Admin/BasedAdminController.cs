using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EdUCRequest.Areas.Admin
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BaseAdminController : Controller
    {
        protected bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }
    }
}