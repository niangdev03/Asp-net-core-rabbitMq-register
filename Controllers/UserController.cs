namespace UserRegistration.API.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserRegistration.API.Data;
using UserRegistration.API.DTOs;
using UserRegistration.API.Models;
using UserRegistration.API.Services;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<UserController> _logger;

    public UserController(
        AppDbContext context, 
        IEventPublisher eventPublisher,
        ILogger<UserController> logger)
    {
        _context = context;
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserRegistrationDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Vérifier si l'email existe déjà
        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower()))
        {
            return Conflict(new { message = "Cet email est déjà utilisé" });
        }
        // Créer l'utilisateur
        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email.ToLower()
        };
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Utilisateur créé: {user.Email} (ID: {user.Id})");

        // Je publie l'événement
        var userEvent = new UserRegisteredEvent
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            RegisteredAt = user.CreatedAt
        };
        _eventPublisher.PublishUserRegistered(userEvent);
        return CreatedAtAction(
            nameof(GetUser), 
            new { id = user.Id }, 
            new {message = "Inscription réussie",userId = user.Id,email = user.Email}
        );
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        
        if (user == null)
            return NotFound(new { message = "Utilisateur non trouvé" });

        return Ok(user);
    }


    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _context.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
        return Ok(new { count = users.Count, users });
    }
}
