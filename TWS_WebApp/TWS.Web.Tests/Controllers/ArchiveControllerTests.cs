using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TWS.Web.Controllers;
using TWS.Web.Data;
using TWS.Web.Models;
using Xunit;

namespace TWS.Web.Tests.Controllers
{
    public class ArchiveControllerTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly ArchiveController _controller;

        public ArchiveControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _context = new ApplicationDbContext(options, mockHttpContextAccessor.Object);
            var logger = new LoggerFactory().CreateLogger<ArchiveController>();
            _controller = new ArchiveController(logger, _context);
            
            // Set up HTTP context
            var httpContext = new DefaultHttpContext();
            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = httpContext
            };
            
            // Seed test data
            SeedTestData();
        }
        
        private void SeedTestData()
        {
            var theme = new Theme { ThemeId = 1, Name = "Test Theme", Type = ThemeType.General };
            var story = new Story 
            { 
                Id = 1, 
                Title = "Test Story", 
                Synopsis = "Test Synopsis",
                PublishDate = DateTime.Today,
                FullText = "Test content",
                ImageUrl = "test.jpg"
            };
            var broadcast = new Broadcast 
            { 
                BroadcastId = 1, 
                StoryId = 1, 
                Story = story,
                BroadcastDate = DateTime.Today 
            };
            
            _context.Themes.Add(theme);
            _context.Stories.Add(story);
            _context.Broadcasts.Add(broadcast);
            _context.SaveChanges();
        }

        [Fact]
        public async Task Index_WithEmptyQuery_ReturnsView()
        {
            // Act
            var result = await _controller.Index(query: "");

            // Assert
            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public async Task Index_WithOnlySpecialCharacters_ReturnsView()
        {
            // Act - This should sanitize to empty and not use FTS5
            var result = await _controller.Index(query: "\"'.*+");

            // Assert
            Assert.IsType<ViewResult>(result);
        }

        public void Dispose()
        {
            _context.Dispose();
            _controller.Dispose();
        }
    }
}