using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static List<User> _users = new List<User>();
        private static int _nextId = 1;

        // GET api/users - Get all users
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_users);
        }

        // GET api/users/{id} - Get a single user by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found." });

            return Ok(user);
        }

        // POST api/users - Create a new user
        [HttpPost]
        public IActionResult Create([FromBody] User user)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(user.Name))
                return BadRequest(new { message = "Name is required." });

            if (string.IsNullOrWhiteSpace(user.Email))
                return BadRequest(new { message = "Email is required." });

            if (!user.Email.Contains("@") || !user.Email.Contains("."))
                return BadRequest(new { message = "Email format is invalid." });

            if (user.Age <= 0 || user.Age > 120)
                return BadRequest(new { message = "Age must be between 1 and 120." });

            if (_users.Any(u => u.Email == user.Email))
                return Conflict(new { message = "A user with this email already exists." });

            user.Id = _nextId++;
            _users.Add(user);

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        // PUT api/users/{id} - Update an existing user
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] User updatedUser)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found." });

            // Validation
            if (string.IsNullOrWhiteSpace(updatedUser.Name))
                return BadRequest(new { message = "Name is required." });

            if (string.IsNullOrWhiteSpace(updatedUser.Email))
                return BadRequest(new { message = "Email is required." });

            if (!updatedUser.Email.Contains("@") || !updatedUser.Email.Contains("."))
                return BadRequest(new { message = "Email format is invalid." });

            if (updatedUser.Age <= 0 || updatedUser.Age > 120)
                return BadRequest(new { message = "Age must be between 1 and 120." });

            // Check email conflict (excluding current user)
            if (_users.Any(u => u.Email == updatedUser.Email && u.Id != id))
                return Conflict(new { message = "Another user with this email already exists." });

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Age = updatedUser.Age;

            return Ok(user);
        }

        // DELETE api/users/{id} - Delete a user
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound(new { message = $"User with ID {id} not found." });

            _users.Remove(user);
            return Ok(new { message = $"User with ID {id} deleted successfully." });
        }
    }
}
