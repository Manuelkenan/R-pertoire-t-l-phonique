[ApiController]
[Route("api/[controller]")]
public class ContactsController : ControllerBase
{
    private static List<Contact> _contacts = new List<Contact>();

    // 1. GET: api/contacts (Liste)
    [HttpGet]
    public ActionResult<IEnumerable<Contact>> GetAll() => Ok(_contacts);

    // 2. GET: api/contacts/{id} (Par Id)
    [HttpGet("{id}")]
    public ActionResult<Contact> GetById(int id)
    {
        var contact = _contacts.FirstOrDefault(c => c.Id == id);
        return contact == null ? NotFound() : Ok(contact);
    }

    // 3. POST: api/contacts (Ajout)
    [HttpPost]
    public ActionResult Post(Contact contact)
    {
        _contacts.Add(contact);
        return CreatedAtAction(nameof(GetById), new { id = contact.Id }, contact);
    }

    // DÉFI SPÉCIFIQUE : Recherche par ville
    [HttpGet("search/{ville}")]
    public ActionResult<IEnumerable<Contact>> GetByVille(string ville)
    {
        var result = _contacts.Where(c => c.Ville.ToLower() == ville.ToLower()).ToList();
        return Ok(result);
    }
}