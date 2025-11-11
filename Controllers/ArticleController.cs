using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using  Fermy_BackEnd.DTOs;
using  Fermy_BackEnd.Models.Data;
using System;

namespace Fermy_BackEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ArticleController : ControllerBase
    {
        private readonly DbEntity _context;

        public ArticleController(DbEntity context)
        {
            _context = context;
        }


        // Add new article
        [HttpPost("add-article")]
        public async Task<IActionResult> AddArticle(ArticleDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var lawExists = await _context.Laws.AnyAsync(l => l.Id == dto.LawId);
            if (!lawExists)
                return BadRequest(new { success = false, message = "Invalid LawId" });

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

            return Ok(new { success = true, message = "Article added successfully", data = article });
        }


        // Get all articles
        [HttpGet("all-articles")]
        public async Task<IActionResult> GetAllArticles()
        {
            var articles = await _context.Articles.Include(a => a.Law).ToListAsync();
            return Ok(articles);
        }

        // Get article by ID
        [HttpGet("get-article-by-id/{id:guid}")]
        public async Task<IActionResult> GetArticleById(Guid id)
        {
            var article = await _context.Articles.Include(a => a.Law).FirstOrDefaultAsync(a => a.Id == id);
            if (article == null)
                return NotFound(new { success = false, message = "Article not found" });

            return Ok(article);
        }

        // Get articles by law ID
        [HttpGet("articles-by-law-id/{lawId:guid}")]
        public async Task<IActionResult> GetArticlesByLawId(Guid lawId)
        {
            var lawExists = await _context.Laws.AnyAsync(l => l.Id == lawId);
            if (!lawExists)
                return NotFound(new { success = false, message = "Law not found" });

            var articles = await _context.Articles.Where(a => a.LawId == lawId).ToListAsync();
            return Ok(articles);
        }


        // Update article
        [HttpPut("update-article/{id:guid}")]
        public async Task<IActionResult> UpdateArticle(Guid id, ArticleDto dto)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return NotFound(new { success = false, message = "Article not found" });

            article.ArticleNumber = dto.ArticleNumber;
            article.Title = dto.Title;
            article.FullText = dto.FullText;
            article.LawId = dto.LawId;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Article updated successfully" , data = article});
        }

        // Delete article
        [HttpDelete("delete-article/{id:guid}")]
        public async Task<IActionResult> DeleteArticle(Guid id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null)
                return NotFound(new { success = false, message = "Article not found" });

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "Article deleted successfully" });
        }
    }
}
