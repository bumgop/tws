using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using TWS.Web.Areas.Admin.Controllers;
using TWS.Web.Areas.Admin.ViewModels;
using TWS.Web.Models;
using TWS.Web.Services;
using Xunit;
using System;

namespace TWS.Web.Tests.Controllers
{
    public class UsersControllerTests
    {
        private readonly Mock<UserManager<ApplicationUser>> _mockUserManager;
        private readonly Mock<IHtmlSanitizerService> _mockSanitizer;
        private readonly UsersController _controller;

        public UsersControllerTests()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            _mockUserManager = new Mock<UserManager<ApplicationUser>>(
                store.Object, 
                Mock.Of<IOptions<IdentityOptions>>(),
                Mock.Of<IPasswordHasher<ApplicationUser>>(),
                Array.Empty<IUserValidator<ApplicationUser>>(),
                Array.Empty<IPasswordValidator<ApplicationUser>>(),
                Mock.Of<ILookupNormalizer>(),
                Mock.Of<IdentityErrorDescriber>(),
                Mock.Of<IServiceProvider>(),
                Mock.Of<ILogger<UserManager<ApplicationUser>>>());
            _mockSanitizer = new Mock<IHtmlSanitizerService>();
            _controller = new UsersController(_mockUserManager.Object, _mockSanitizer.Object);
        }

        [Fact]
        public async Task Create_SanitizesUserInput()
        {
            // Arrange
            var vm = new CreateUserViewModel
            {
                UserName = "<script>alert('xss')</script>testuser",
                Email = "<script>alert('xss')</script>test@example.com",
                Password = "ValidPassword123!",
                ConfirmPassword = "ValidPassword123!"
            };

            _mockSanitizer.Setup(s => s.Sanitize(It.IsAny<string>()))
                .Returns<string>(input => input.Replace("<script>alert('xss')</script>", ""));

            _mockUserManager.Setup(um => um.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _controller.Create(vm);

            // Assert
            _mockSanitizer.Verify(s => s.Sanitize(It.Is<string>(str => str.Contains("testuser"))), Times.Once);
            _mockSanitizer.Verify(s => s.Sanitize(It.Is<string>(str => str.Contains("test@example.com"))), Times.Once);
        }

        [Fact]
        public async Task Edit_SanitizesUserInput()
        {
            // Arrange
            var user = new ApplicationUser { Id = "1", UserName = "testuser", Email = "test@example.com" };
            var vm = new EditUserViewModel
            {
                Id = "1",
                UserName = "<script>alert('xss')</script>newuser",
                Email = "<script>alert('xss')</script>new@example.com"
            };

            _mockUserManager.Setup(um => um.FindByIdAsync("1")).ReturnsAsync(user);
            _mockUserManager.Setup(um => um.UpdateAsync(It.IsAny<ApplicationUser>())).ReturnsAsync(IdentityResult.Success);
            _mockSanitizer.Setup(s => s.Sanitize(It.IsAny<string>()))
                .Returns<string>(input => input.Replace("<script>alert('xss')</script>", ""));

            // Act
            var result = await _controller.Edit(vm);

            // Assert
            _mockSanitizer.Verify(s => s.Sanitize(It.Is<string>(str => str.Contains("newuser"))), Times.Once);
            _mockSanitizer.Verify(s => s.Sanitize(It.Is<string>(str => str.Contains("new@example.com"))), Times.Once);
        }
    }
}