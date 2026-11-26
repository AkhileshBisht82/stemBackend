using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;
using STEMApp.Core.Enums;

namespace STEMApp.API.Controllers
{
    [ApiController]
    [Route("api/parent")]
    [Authorize]
    [Produces("application/json")]
    public class ParentController : ControllerBase
    {
        private readonly IParentRelationshipService _parentRelationshipService;

        public ParentController(IParentRelationshipService parentRelationshipService)
        {
            _parentRelationshipService = parentRelationshipService;
        }

        [HttpPost("invitations")]
        [Authorize(Roles = nameof(UserRole.Parent))]
        [ProducesResponseType(typeof(ParentLinkRequestResponseDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RequestLink([FromBody] ParentLinkRequestDto request)
        {
            try
            {
                var result = await _parentRelationshipService.RequestLinkAsync(GetUserId(), request);
                return StatusCode(201, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("invitations")]
        [Authorize(Roles = nameof(UserRole.Student))]
        [ProducesResponseType(typeof(IReadOnlyList<ParentLinkRequestResponseDto>), 200)]
        public async Task<IActionResult> GetPendingInvitations()
        {
            return Ok(await _parentRelationshipService.GetPendingRequestsForStudentAsync(GetUserId()));
        }

        [HttpPost("invitations/{id:guid}/accept")]
        [Authorize(Roles = nameof(UserRole.Student))]
        [ProducesResponseType(typeof(ParentLinkRequestResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AcceptInvitation(Guid id)
        {
            return await RespondToInvitation(id, accept: true);
        }

        [HttpPost("invitations/{id:guid}/reject")]
        [Authorize(Roles = nameof(UserRole.Student))]
        [ProducesResponseType(typeof(ParentLinkRequestResponseDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RejectInvitation(Guid id)
        {
            return await RespondToInvitation(id, accept: false);
        }

        [HttpGet("children")]
        [Authorize(Roles = nameof(UserRole.Parent))]
        [ProducesResponseType(typeof(IReadOnlyList<ChildSummaryDto>), 200)]
        public async Task<IActionResult> GetChildren()
        {
            return Ok(await _parentRelationshipService.GetChildrenAsync(GetUserId()));
        }

        private async Task<IActionResult> RespondToInvitation(Guid id, bool accept)
        {
            try
            {
                var result = await _parentRelationshipService.RespondToRequestAsync(
                    GetUserId(), id, new RespondToParentLinkRequest { Accept = accept });
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private Guid GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            return claim != null && Guid.TryParse(claim.Value, out var userId)
                ? userId
                : throw new UnauthorizedAccessException("Invalid user token.");
        }
    }
}
