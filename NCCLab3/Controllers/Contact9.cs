using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using NCCLab3.Models;

public class Contact9: Controller
{
    private ContactContext _context;

    public Contact9()
    {
        _context = new ContactContext();
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
    [HttpGet]
    public IActionResult GetDetails()
    {

        return View(_context.ContactEF.ToList());
    }

    [HttpPost]
    public IActionResult Post(Contacts contact)
    {
        _context.ContactEF.Add(new Contacts
        {
            Name = contact.Name,
            Message = contact.Message,
        });
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

}
