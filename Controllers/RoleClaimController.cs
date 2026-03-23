using LMSEAPSYSTEM.Models.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LMSEAPSYSTEM.Controllers
{
    public class RoleClaimController : Controller
    {
        private readonly LMSEAPDbContext _dbContext;
        public RoleClaimController( LMSEAPDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var roleClaims= _dbContext.RoleClaims.Include(rc=>rc.UserRole)
                                                  .Include(rc=>rc.Permission).ToList();
            return View(roleClaims);
        }
        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }
    }
}
