using Crud_Application_Backend.Models;
using Crud_Application_Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.Xml;

namespace Crud_Application_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private ApplicationDbContext _context;

        public ClientController(ApplicationDbContext context)
        {
            _context = context; 

        }


        [HttpGet]
        public List<Client> GetClients()
        {
            return _context.Clients.OrderByDescending(c => c.Id).ToList();

        }


        [HttpGet("{id}")]
        public IActionResult GetByIdClient(int id)
        {
            var client = _context.Clients.Find(id);
            if (client == null)
            {

                return NotFound();
            }
            return Ok(client);


        }

        [HttpPost]
        public IActionResult CreateClient(Client dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            var otherClient = _context.Clients
                .FirstOrDefault(c => c.Email == dto.Email);

            if (otherClient != null)
            {
                ModelState.AddModelError("Email", "The Email Address is already used");

                return BadRequest(new ValidationProblemDetails(ModelState));
            }

            var data = new Client
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address,
                Status = dto.Status,
                CreatedAt = DateTime.Now,
            };

            _context.Clients.Add(data);

            _context.SaveChanges();

            return CreatedAtAction(nameof(GetByIdClient), new { id = data.Id }, data);
        }


        [HttpPut("{id}")]
        public IActionResult EditClient(int id, Client dto)
        {
            var otherClient = _context.Clients.FirstOrDefault(c => c.Id != id && c.Email == dto.Email);
            if (otherClient != null)
            {
                ModelState.AddModelError("Email", "The Email is Address is already used");
                var validation = new ValidationProblemDetails(ModelState);
                return BadRequest(validation);

            }
            var client = _context.Clients.Find(id);
            if (client == null)
            {
                return NotFound();
            }

            client.FirstName = dto.FirstName;
            client.LastName = dto.LastName;
            client.Email = dto.Email;
            client.Phone = dto.Phone;
            client.Address = dto.Address;
            client.Status = dto.Status;

            _context.SaveChanges(); //save changes/
            return Ok(client);

        }


        [HttpDelete("{id}")]
        public IActionResult DeleteClient(int id)
        {
         
            var client = _context.Clients.Find(id);
            if (client == null)
            {
                return NotFound();
            }
            _context.Clients.Remove(client);
            _context.SaveChanges();
            return Ok();

        }
    }
}
