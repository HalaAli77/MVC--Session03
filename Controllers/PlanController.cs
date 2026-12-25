using GymManagementMVC.Models;
using GymManagementMVC.Repositories;
using GymManagementMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementMVC.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepository;

    // Dependency Injection gives the repository to the controller.
    public PlanController(IPlanRepository planRepository)
    {
        _planRepository = planRepository;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Gym Plans";
        ViewBag.PageMessage = "Choose a plan or edit an existing one.";

        var plans = await _planRepository.GetAllAsync();
        return View(plans);
    }

    // GET: /Plan/Edit/1
    [HttpGet]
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

        var model = new UpdatePlanViewModel
        {
            Id = plan.Id,
            PlanName = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        };

        ViewData["Title"] = "Edit Plan";
        ViewBag.MaxDays = 365;

        return View(model);
    }

    // POST: /Plan/Edit/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Edit Plan";
            ViewBag.MaxDays = 365;
            return View(model);
        }

        var plan = await _planRepository.GetByIdAsync(id);

        if (plan == null)
        {
            return NotFound();
        }

        // Copy only the fields that the user is allowed to edit.
        plan.Description = model.Description;
        plan.DurationDays = model.DurationDays;
        plan.Price = model.Price;

        await _planRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = "Plan updated successfully.";

        // Post / Redirect / Get (PRG).
        return RedirectToAction(nameof(Index));
    }

    // GET: /Plan/Create
    [HttpGet]
    public IActionResult Create()
    {
        ViewData["Title"] = "Create Plan";
        return View();
    }

    // POST: /Plan/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Plan plan)
    {
        if (!ModelState.IsValid)
        {
            return View(plan);
        }

        await _planRepository.AddAsync(plan);
        await _planRepository.SaveChangesAsync();

        TempData["SuccessMessage"] = "Plan created successfully.";
        return RedirectToAction(nameof(Index));
    }
}
