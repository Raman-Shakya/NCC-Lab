using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using NCCLab3.Models;

public class Contact8: Controller
{
    private SqlConnection _conn;

    public Contact8()
    {
        _conn = new SqlConnection("Server = RAMAN\\SQLEXPRESS; Database = ncc_lab; Trusted_Connection = True; TrustServerCertificate = True; ");
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
    [HttpGet]
    public IActionResult GetDetails()
    {
        SqlCommand cmd = new SqlCommand("SELECT * FROM Contact", _conn);
        List<Contacts> _list = new List<Contacts>();
        _conn.Open();
        SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            _list.Add(new Contacts
            {
                Id = Convert.ToInt32(reader["Id"]),
                Name = reader["Name"].ToString() ?? "",
                Message = reader["Message"].ToString() ?? ""
            });
        }
        _conn.Close();
        return View(_list);
    }

    [HttpPost]
    public IActionResult Post(Contacts contact)
    {

        SqlCommand cmd = new SqlCommand("INSERT INTO Contact (Id, Name, Message) VALUES (" + contact.Id + ", '" + contact.Name + "', '" + contact.Message + "')", _conn);
        _conn.Open();
        cmd.ExecuteNonQuery();
        _conn.Close();
        return RedirectToAction("Index");
    }

}
