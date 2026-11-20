using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using STEMApp.Application.DTOs;
using STEMApp.Application.Interfaces;

namespace STEMApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class KitsController : ControllerBase
    {
        private readonly IKitService _kitService;

        public KitsController(IKitService kitService)
        {
            _kitService = kitService;
        }

        /// <summary>
        /// Get all available STEM kits
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<KitDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var kits = await _kitService.GetAllKitsAsync();
            return Ok(kits);
        }

        /// <summary>
        /// Get kit details by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(KitDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var kit = await _kitService.GetKitByIdAsync(id);
            if (kit == null) return NotFound();
            return Ok(kit);
        }

        /// <summary>
        /// Activate a physical kit using the code from the box / course card
        /// </summary>
        [Authorize]
        [HttpPost("activate")]
        [ProducesResponseType(typeof(UserKitDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Activate([FromBody] ActivateKitRequest request)
        {
            try
            {
                var result = await _kitService.ActivateKitAsync(GetUserId(), request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get all kits activated by the current user
        /// </summary>
        [Authorize]
        [HttpGet("my")]
        [ProducesResponseType(typeof(IReadOnlyList<UserKitDto>), 200)]
        public async Task<IActionResult> GetMyKits()
        {
            var kits = await _kitService.GetUserKitsAsync(GetUserId());
            return Ok(kits);
        }

        private Guid GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            return Guid.Parse(claim!.Value);
        }
    }
}
