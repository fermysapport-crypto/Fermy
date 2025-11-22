using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Fermy_BackEnd.DTOs;
using Fermy_BackEnd.Models.Data;
using System;
using System.Threading.Tasks;
using System.Linq;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ArticleController : ControllerBase
    {
        private readonly DbEntity _context;
        private readonly IStringLocalizer<ArticleController> _localizer;

        public ArticleController(DbEntity context, IStringLocalizer<ArticleController> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        // Add new article
        [HttpPost("add-article")]
        public async Task<IActionResult> AddArticle(ArticleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Invalid data."]
                });

            var lawExists = await _context.Laws.AnyAsync(l => l.Id == dto.LawId);
            if (!lawExists)
                return BadRequest(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Invalid LawId."]
                });

            var article = new Article
            {
                Id = Guid.NewGuid(),
                ArticleNumber = dto.ArticleNumber,
                Title = dto.Title,
                FullText = dto.FullText,
                LawId = dto.LawId
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = article,
                message = _localizer["Article added successfully."]
            });
        }

        // Get all articles
        [HttpGet("all-articles")]
        public async Task<IActionResult> GetAllArticles()
        {
            var articles = await _context.Articles.Include(a => a.Law).ToListAsync();

            return Ok(new
            {
                signal = true,
                data = articles,
                message = _localizer["Articles retrieved successfully."]
            });
        }

        // Get article by ID
        [HttpGet("get-article-by-id/{id:guid}")]
        public async Task<IActionResult> GetArticleById(Guid id)
        {
            var article = await _context.Articles.Include(a => a.Law).FirstOrDefaultAsync(a => a.Id == id);
            if (article == null)
                return NotFound(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Article not found."]
                });

            return Ok(new
            {
                signal = true,
                data = article,
                message = _localizer["Article retrieved successfully."]
            });
        }

        // Get articles by law ID
        [HttpGet("articles-by-law-id/{lawId:guid}")]
        public async Task<IActionResult> GetArticlesByLawId(Guid lawId)
        {
            var lawExists = await _context.Laws.AnyAsync(l => l.Id == lawId);
            if (!lawExists)
                return NotFound(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Law not found."]
                });

            var articles = await _context.Articles.Where(a => a.LawId == lawId).ToListAsync();

            return Ok(new
            {
                signal = true,
                data = articles,
                message = _localizer["Articles retrieved successfully."]
            });
        }

        // Update article
        [HttpPut("update-article/{id:guid}")]
        public async Task<IActionResult> UpdateArticle(Guid id, ArticleDto dto)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return NotFound(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Article not found."]
                });

            if (dto.ArticleNumber != null)
                article.ArticleNumber = dto.ArticleNumber;

            if (dto.Title != null)
                article.Title = dto.Title;

            if (dto.FullText != null)
                article.FullText = dto.FullText;

            if (dto.LawId != null)
                article.LawId = dto.LawId;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = article,
                message = _localizer["Article updated successfully."]
            });
        }

        // Delete article
        [HttpDelete("delete-article/{id:guid}")]
        public async Task<IActionResult> DeleteArticle(Guid id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return NotFound(new
                {
                    signal = false,
                    data = (object)null,
                    message = _localizer["Article not found."]
                });

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                signal = true,
                data = (object)null,
                message = _localizer["Article deleted successfully."]
            });
        }
    }
}
