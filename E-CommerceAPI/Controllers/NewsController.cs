using E_CommerceAPI.DTOs;
using E_CommerceAPI.DTOs.News;
using E_CommerceAPI.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NewsController : ControllerBase
    {
        private readonly INewsService _newsService;

        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginatedRequestDto dto)
        {
            try
            {
                var result = await _newsService.GetAllNews(dto.Page, dto.Pagesize);
                return Ok(result);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _newsService.GetNewsById(id);
                return Ok(result);
            }
            catch (Exception e)
            {
                return NotFound(e.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddNews([FromForm] NewsAddRequestDto dto)
        {
            try
            {
                var result = await _newsService.AddNews(dto);
                return Created("", result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNews(int id, [FromForm] NewsUpdateRequestDto dto)
        {
            try
            {
                var result = await _newsService.UpdateNews(id, dto);
                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteNews(int id)
        {
            try
            {
                await _newsService.DeleteNews(id);
                return NoContent();
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("export/csv")]
        public async Task<IActionResult> ExportToCsv()
        {
            var csv = await _newsService.ExportNewsToCsv();
            return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", $"NewsListing_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }

        [HttpGet("export/excel")]
        public async Task<IActionResult> ExportToExcel()
        {
            var excelBytes = await _newsService.ExportNewsToExcel();
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"NewsListing_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }
    }
}