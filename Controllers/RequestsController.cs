using Microsoft.AspNetCore.Mvc;


namespace FeatureRequestForum.Controllers;



public class RequestsController : Controller
{
    // GET: RequestsController
public ActionResult Index()
{
        return View();
    }
    
}

