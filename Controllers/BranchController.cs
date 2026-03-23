using LMSEAPSYSTEM.Models.ApplicationContext;
using LMSEAPSYSTEM.Models.Departments_and_Branches;
using Microsoft.AspNetCore.Mvc;

namespace LMSEAPSYSTEM.Controllers
{
    public class BranchController : Controller
    {
        private readonly LMSEAPDbContext _dbContext;
        public BranchController( LMSEAPDbContext dbContext )=>_dbContext = dbContext;
        public IActionResult Index()
        {
            var branches = _dbContext.Branches.ToList();
            return View(branches);
        }
        [HttpGet]
        public IActionResult Create()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Create(Branch branch) {
            _dbContext.Branches.Add(branch);
            _dbContext.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var branch = _dbContext.Branches.FirstOrDefault(b => b.BranchId == id);
            return View(branch);
        }
        [HttpPost]
        public IActionResult Edit(Branch branch)
        {
            _dbContext.Branches.Update(branch);
            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var branch = _dbContext.Branches.FirstOrDefault(a => a.BranchId == id);
            return View(branch);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var branch = _dbContext.Branches.FirstOrDefault(b => b.BranchId == id);
            return View(branch);
        }
        [HttpPost]
        public IActionResult Delete(Branch branch)
        {
            _dbContext.Branches.Remove(branch);
            _dbContext.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
