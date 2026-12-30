using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    // GET /users
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_userService.GetAll());
    }

    // GET /users/1
    [HttpGet("{id:min(0)}")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
        {
            return ValidationProblem(
                new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        ["id"] = ["ID must be greater than 0."]
                    }));
        }

        var user = _userService.GetById(id);

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    // POST /users
    [HttpPost]
    public IActionResult Create([FromBody] User user)
    {
        var errors = ValidateUser(user);

        if (errors.Count > 0)
        {
            return ValidationProblem(
                new ValidationProblemDetails(errors));
        }

        var newUser = _userService.Create(user);

        return Created($"/users/{newUser.Id}", newUser);
    }

    // PUT /users/1
    [HttpPut("{id:min(0)}")]
    public IActionResult Update(int id, [FromBody] User updatedUser)
    {
        if (id <= 0)
        {
            return ValidationProblem(
                new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        ["id"] = ["ID must be greater than 0."]
                    }));
        }

        var errors = ValidateUser(updatedUser);

        if (errors.Count > 0)
        {
            return ValidationProblem(
                new ValidationProblemDetails(errors));
        }

        var user = _userService.Update(id, updatedUser);

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    // DELETE /users/1
    [HttpDelete("{id:min(0)}")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
        {
            return ValidationProblem(
                new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        ["id"] = ["ID must be greater than 0."]
                    }));
        }

        var deleted = _userService.Delete(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    private static Dictionary<string, string[]> ValidateUser(User user)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(user.Name))
        {
            errors[nameof(user.Name)] =
                ["Name is required and cannot be blank."];
        }

        if (user.Age < 0 || user.Age > 120)
        {
            errors[nameof(user.Age)] =
                ["Age must be between 0 and 120."];
        }

        return errors;
    }
}