using Microsoft.AspNetCore.Mvc;
using FeatureRequestForum.Repositories;
using FeatureRequestForum.Models;
using FeatureRequestForum.Models.ViewModels;

namespace FeatureRequestForum.Controllers;

public class RequestsController : Controller
{
    private readonly IFeatureRequestRepository _featureRequestRepository;

    public RequestsController(IFeatureRequestRepository featureRequestRepository)
    {
        _featureRequestRepository = featureRequestRepository;
    }

    // GET: /Requests
    public async Task<IActionResult> Index()
    {
        var featureRequests = await _featureRequestRepository.GetAllAsync();
        return View(featureRequests);
    }

    // GET: /Requests/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Requests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateFeatureRequestViewModel model)
    {
 
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var productArea = model.ProductArea;
        if (productArea is null)
        {
            ModelState.AddModelError(nameof(model.ProductArea), "Product area is required.");
            return View(model);
        }

        var featureRequest = new FeatureRequest
        {
            Title = model.Title,
            Description = model.Description,
            ProductArea = productArea.Value,
            CreatedBy = "Anonymous", // TODO Replace with real user details once authentication is added.
            CreatedAt = DateTime.UtcNow
        };

        await _featureRequestRepository.CreateAsync(featureRequest);
        return RedirectToAction(nameof(Index));
    }
}



