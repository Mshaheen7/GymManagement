using Microsoft.AspNetCore.Mvc;

public class MembersController : Controller
{
    static List<Member> _store = new()
    {
        new Member { Id = 1, Name = "Ahmed", Age = 25 },
        new Member { Id = 2, Name = "Sara", Age = 22 }
    };

    public IActionResult Index() => View(_store);

    // GET /Members/Details/2?sort=name
    public IActionResult Details(int id, string sort)
    {
        var m = _store.FirstOrDefault(x => x.Id == id);
        if (m is null) return NotFound();       // 404
        return View(m);                         // 200 + HTML
    }

    public IActionResult GetJson() => Json(_store);
    public IActionResult Go() => RedirectToAction("Index");
    public IActionResult Hello() => Content("Welcome to the Gym");

    // Complex type binding
    [HttpPost]
    public IActionResult Create([FromForm] Member m)
    {
        _store.Add(m);
        return RedirectToAction("Index");
    }

    [NonAction]
    public void Helper() { }
}