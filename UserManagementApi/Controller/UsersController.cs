using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static ConcurrentDictionary<int, User> users = new ConcurrentDictionary<int, User>();
    private static int nextId = 4; // Start from 4 since we pre-populate 3 users

    static UsersController()
    {
        users.TryAdd(1, new User { UserId = 1, UserName = "Alice" });
        users.TryAdd(2, new User { UserId = 2, UserName = "Bob" });
        users.TryAdd(3, new User { UserId = 3, UserName = "Charlie" });
    }

    // GET: api/users
[HttpGet]
public ActionResult<IEnumerable<User>> GetAllUsers(
    [FromQuery] string? search,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
{
    var query = users.Values.AsQueryable();

    // Filtering
    if (!string.IsNullOrWhiteSpace(search))
    {
        query = query.Where(u => u.UserName.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

    var totalUsers = query.Count();
    var pagedUsers = query
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToList();

    // Add pagination metadata to headers
    Response.Headers["X-Total-Count"] = totalUsers.ToString();
    Response.Headers["X-Page-Number"] = pageNumber.ToString();
    Response.Headers["X-Page-Size"] = pageSize.ToString();

     return Ok(pagedUsers);
}

    // GET: api/users/{id}
    [HttpGet("{id}")]
    public ActionResult<User> GetUserById(int id)
    {
        if (users.TryGetValue(id, out var user))
            return Ok(user);
        return NotFound();
    }

    // POST: api/users
    [HttpPost]
    public ActionResult<User> CreateUser(User newUser)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        int id = nextId++;
        newUser.UserId = id;
        users[id] = newUser;
        return CreatedAtAction(nameof(GetUserById), new { id = newUser.UserId }, newUser);
    }

    // PUT: api/users/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateUser(int id, User updatedUser)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!users.ContainsKey(id))
            return NotFound();

        updatedUser.UserId = id;
        users[id] = updatedUser;
        return NoContent();
    }

    // DELETE: api/users/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        if (users.TryRemove(id, out _))
            return NoContent();
        return NotFound();
    }
}
