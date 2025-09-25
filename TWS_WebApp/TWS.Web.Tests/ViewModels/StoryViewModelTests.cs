using System.ComponentModel.DataAnnotations;
using TWS.Web.Areas.Admin.ViewModels;
using Xunit;

namespace TWS.Web.Tests.ViewModels
{
    public class StoryViewModelTests
    {
        [Fact]
        public void Title_WithValidLength_PassesValidation()
        {
            // Arrange
            var model = new StoryViewModel
            {
                Title = "Valid Title",
                PublishDate = DateTime.Today
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.DoesNotContain(results, r => r.MemberNames.Contains("Title"));
        }

        [Fact]
        public void Title_ExceedsMaxLength_FailsValidation()
        {
            // Arrange
            var model = new StoryViewModel
            {
                Title = new string('a', 201), // Exceeds 200 character limit
                PublishDate = DateTime.Today
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Contains(results, r => r.MemberNames.Contains("Title"));
        }

        [Fact]
        public void Synopsis_ExceedsMaxLength_FailsValidation()
        {
            // Arrange
            var model = new StoryViewModel
            {
                Title = "Valid Title",
                Synopsis = new string('a', 501), // Exceeds 500 character limit
                PublishDate = DateTime.Today
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Contains(results, r => r.MemberNames.Contains("Synopsis"));
        }

        [Fact]
        public void ImageUrl_WithInvalidUrl_FailsValidation()
        {
            // Arrange
            var model = new StoryViewModel
            {
                Title = "Valid Title",
                ImageUrl = "not-a-valid-url",
                PublishDate = DateTime.Today
            };

            // Act
            var results = ValidateModel(model);

            // Assert
            Assert.Contains(results, r => r.MemberNames.Contains("ImageUrl"));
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