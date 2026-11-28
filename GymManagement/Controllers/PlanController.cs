using GymManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using GymManagement.ViewModels;
namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();
            return View(plans);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var plan = await _planRepository.GetByIdAsync(id);

            if (plan == null)
            {
                return NotFound();
            }

            var viewModel = new UpdatePlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var plan = await _planRepository.GetByIdAsync(id);

            if (plan == null)
            {
                return NotFound();
            }

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description;

            await _planRepository.UpdateAsync(plan);
            TempData["SuccessMessage"] = "Plan updated";
            return RedirectToAction(nameof(Index));
        }
    }
}