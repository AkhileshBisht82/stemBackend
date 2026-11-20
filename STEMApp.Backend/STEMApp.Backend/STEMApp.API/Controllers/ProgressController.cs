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
    [Authorize]
    [Produces("application/json")]
    public class ProgressController : ControllerBase
    {
        private readonly IProgressService _progressService;

        public ProgressController(IProgressService progressService)
        {
            _progressService = progressService;
        }

        /// <summary>
        /// Update build / course / lesson progress
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ProgressDto), 200)]
        public async Task<IActionResult> Update([FromBody] UpdateProgressRequest request)
        {
            var progress = await _progressService.UpdateProgressAsync(GetUserId(), request);
            return Ok(progress);
        }

        /// <summary>
        /// Get all progress records of current user
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ProgressDto>), 200)]
        public async Task<IActionResult> GetMyProgress()
        {
            var list = await _progressService.GetUserProgressAsync(GetUserId());
            return Ok(list);
        }

        /// <summary>
        /// Get summary statistics (models completed, badges, time spent...)
        /// </summary>
        [HttpGet("stats")]
        [ProducesResponseType(typeof(UserStatsDto), 200)]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _progressService.GetUserStatsAsync(GetUserId());
            return Ok(stats);
        }

        private Guid GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            return Guid.Parse(claim!.Value);
        }
    }
}
