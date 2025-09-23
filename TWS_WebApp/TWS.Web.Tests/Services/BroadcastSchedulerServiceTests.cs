using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using TWS.Web.Data;
using TWS.Web.Models;
using TWS.Web.Services;
using Xunit;

namespace TWS.Web.Tests.Services
{
    public class BroadcastSchedulerServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly Mock<IServiceProvider> _serviceProviderMock;
        private readonly Mock<IAuditLogger> _auditLoggerMock;
        private readonly Mock<ILogger<BroadcastSchedulerService>> _loggerMock;

        public BroadcastSchedulerServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _context = new ApplicationDbContext(options, httpContextAccessorMock.Object);

            _auditLoggerMock = new Mock<IAuditLogger>();
            _loggerMock = new Mock<ILogger<BroadcastSchedulerService>>();

            var serviceProviderMock = new Mock<IServiceProvider>();
            serviceProviderMock.Setup(x => x.GetService(typeof(ApplicationDbContext))).Returns(_context);
            serviceProviderMock.Setup(x => x.GetService(typeof(IAuditLogger))).Returns(_auditLoggerMock.Object);

            var scopeMock = new Mock<IServiceScope>();
            scopeMock.Setup(x => x.ServiceProvider).Returns(serviceProviderMock.Object);

            var scopeFactoryMock = new Mock<IServiceScopeFactory>();
            scopeFactoryMock.Setup(x => x.CreateScope()).Returns(scopeMock.Object);

            _serviceProviderMock = new Mock<IServiceProvider>();
            _serviceProviderMock.Setup(x => x.GetService(typeof(IServiceScopeFactory))).Returns(scopeFactoryMock.Object);
        }

        [Fact]
        public async Task ProcessesDueBroadcasts()
        {
            // Arrange
            var story = new Story { Title = "Test Story", PublishDate = DateTime.Today.AddDays(-1) };
            _context.Stories.Add(story);
            await _context.SaveChangesAsync();

            var scheduledBroadcast = new ScheduledBroadcast
            {
                StoryId = story.Id,
                ScheduledDateTime = DateTime.UtcNow.AddMinutes(-1),
                IsPublished = false
            };
            _context.ScheduledBroadcasts.Add(scheduledBroadcast);
            await _context.SaveChangesAsync();

            var service = new BroadcastSchedulerService(_serviceProviderMock.Object, _loggerMock.Object);
            var cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromSeconds(2));

            // Act
            await service.StartAsync(cts.Token);
            await Task.Delay(1500);
            await service.StopAsync(cts.Token);

            // Assert
            var updatedBroadcast = await _context.ScheduledBroadcasts.FirstAsync();
            Assert.True(updatedBroadcast.IsPublished);
            _auditLoggerMock.Verify(a => a.LogAsync("BroadcastPublished", It.IsAny<string>(), "Stories", It.IsAny<object>(), null, null), Times.Once);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
