using AssetLog.Api.DTOs;
using AssetLog.Api.Models;
using AssetLog.Api.Services.EquipmentService;
using AssetLog.Api.Services.UserService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;

namespace AssetLog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IUserService userService, IEquipmentService equipmentService) : ControllerBase
{
    // GET /users ->  users
    [HttpGet()]
    [Authorize(Roles = "MANAGER")]
    public async Task<ActionResult<List<UserDto>>> GetUsers(
        CancellationToken cancellationToken)
    {
        var users = await userService.GetAllUsers(cancellationToken);
        return Ok(users);
    }

    // GET /users/me ->  my user info
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetMyUser(
        CancellationToken cancellationToken)
    {
        var userNameIdentifier = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(userNameIdentifier, out int id) == false)
            return Unauthorized();

        var user = await userService.GetUsersById(id, cancellationToken);
        return Ok(user);
    }

    // GET /users/{userid} ->  user id
    [HttpGet("{userId:int}")]
    [Authorize(Roles = "MANAGER")]
    public async Task<ActionResult<UserDto>> GetUserId(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await userService.GetUsersById(userId, cancellationToken);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // GET /users/me/material-em-posse 
    [HttpGet("me/material-em-posse")]
    [Authorize]
    public async Task<ActionResult<List<EquipmentDto>>> GetEquipmentByUserId(
        CancellationToken cancellationToken)
    {
        var userNameIdentifier = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(userNameIdentifier, out int id) == false)
            return Unauthorized();

        
        var equipment = await equipmentService.GetEquipmentByUserId(id, cancellationToken);
        return Ok(equipment);
    }

    // POST /users ->  create user
    [HttpPost]
    [Authorize()]
    [AllowAnonymous]
    public async Task<IActionResult> CreateUser(CreateUserDto newUser)
    {
        try
        {
            var user = await userService.CreateUser(newUser);
            return CreatedAtAction(nameof(CreateUser), new { userId = user.Id }, user);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT /users/{userId} ->  update user
    [HttpPut("{userId:int}")]
    [Authorize(Roles = "MANAGER")]
    public async Task<IActionResult> UpdateUser(int userId, UserDto updatedUser)
    {
        try
        {
            var user = await userService.UpdateUser(userId, updatedUser);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT /users/{userId}/deactivate -> soft delete user (isActive = false)
    [HttpPut("{userId:int}/deactivate")]
    [Authorize(Policy = "ItManager")]
    public async Task<ActionResult<UserDto>> DeactivateUser(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        var currentUserClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(currentUserClaim, out int currentUserId) && currentUserId == userId)
        {
            return BadRequest(new { message = "Não pode desativar a sua própria conta." });
        }

        try
        {
            var user = await userService.DeactivateUser(userId, cancellationToken);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT /users/{userId}/activate -> reactivate user (isActive = true)
    [HttpPut("{userId:int}/activate")]
    [Authorize(Policy = "ItManager")]
    public async Task<ActionResult<UserDto>> ActivateUser(
        [FromRoute] int userId,
        CancellationToken cancellationToken)
    {
        try
        {
            var user = await userService.ActivateUser(userId, cancellationToken);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}


