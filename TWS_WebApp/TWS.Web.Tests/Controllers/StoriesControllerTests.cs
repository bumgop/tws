using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using TWS.Web.Areas.Admin.Controllers;
using TWS.Web.Areas.Admin.ViewModels;
using TWS.Web.Data;
using TWS.Web.Models;
using TWS.Web.Services;
using Xunit;

namespace TWS.Web.Tests.Controllers
{
    public class StoriesControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly StoriesController _controller;
        private readonly IHtmlSanitizerService _sanitizer;

        public StoriesControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _context = new ApplicationDbContext(options, mockHttpContextAccessor.Object);
            _sanitizer = new HtmlSanitizerService();
            _controller = new StoriesController(_context, _sanitizer);
        }

        [Fact]
        public async Task Create_SanitizesInput()
        {
            // Arrange
            var vm = new StoryViewModel
            {
                Title = "<script>alert('xss')</script>Test Title",
                Synopsis = "<script>alert('xss')</script>Test Synopsis",
                FullText = "<script>alert('xss')</script><p>Test Content</p>",
                PublishDate = DateTime.Today
            };

            // Act
            var result = await _controller.Create(vm, null);

            // Assert
            var story = await _context.Stories.FirstOrDefaultAsync();
            Assert.NotNull(story);
            Assert.DoesNotContain("<script>", story.Title);
            Assert.DoesNotContain("<script>", story.Synopsis);
            Assert.DoesNotContain("<script>", story.FullText);
            Assert.Contains("Test Title", story.Title);
        }

        [Fact]
        public async Task Delete_ReturnsCorrectViewModel()
        {
            // Arrange
            var story = new Story
            {
                Title = "Test Story",
                PublishDate = DateTime.Today,
                Synopsis = "Test Synopsis"
            };
            _context.Stories.Add(story);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.Delete(story.Id);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<StoryViewModel>(viewResult.Model);
            Assert.Equal(story.Title, model.Title);
            Assert.Equal(story.Id, model.Id);
        }

        [Fact]
        public async Task Delete_WithInvalidId_ReturnsNotFound()
        {
            // Act
            var result = await _controller.Delete(999);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        public void Dispose()
        {
            _context.Dispose();
            _controller.Dispose();
        }
    }
}