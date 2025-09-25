using System.ComponentModel.DataAnnotations;
using TWS.Web.Areas.Admin.ViewModels;
using Xunit;

namespace TWS.Web.Tests.ViewModels
{
    public class UserViewModelTests
    {
        [Fact]
        public void CreateUserViewModel_WithValidData_PassesValidation()
        {
            // Arrange
            var model = new CreateUserViewModel
            {
                UserName = "testuser",
                Email = "test@example.com",
                Password = "ValidPassword123!",
                ConfirmPassword = "ValidPassword123!"
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Empty(results);
        }

        [Fact]
        public void CreateUserViewModel_WithInvalidUsername_FailsValidation()
        {
            // Arrange
            var model = new CreateUserViewModel
            {
                UserName = "ab", // Too short
                Email = "test@example.com",
                Password = "ValidPassword123!",
                ConfirmPassword = "ValidPassword123!"
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Contains(results, r => r.MemberNames.Contains("UserName"));
        }

        [Fact]
        public void CreateUserViewModel_WithInvalidUsernameCharacters_FailsValidation()
        {
            // Arrange
            var model = new CreateUserViewModel
            {
                UserName = "test user!", // Contains invalid characters
                Email = "test@example.com",
                Password = "ValidPassword123!",
                ConfirmPassword = "ValidPassword123!"
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Contains(results, r => r.MemberNames.Contains("UserName"));
        }

        [Fact]
        public void EditUserViewModel_WithShortPassword_FailsValidation()
        {
            // Arrange
            var model = new EditUserViewModel
            {
                UserName = "testuser",
                Email = "test@example.com",
                NewPassword = "short", // Too short
                ConfirmPassword = "short"
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Contains(results, r => r.MemberNames.Contains("NewPassword"));
        }

        private static IList<ValidationResult> ValidateModel(object model)
        {
            var validationResults = new List<ValidationResult>();
            var ctx = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, ctx, validationResults, true);
            return validationResults;
        }
    }
}