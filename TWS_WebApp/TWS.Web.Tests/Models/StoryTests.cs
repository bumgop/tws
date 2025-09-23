using System.ComponentModel.DataAnnotations;
using TWS.Web.Models;
using Xunit;

namespace TWS.Web.Tests.Models
{
    public class StoryTests
    {
        [Fact]
        public void Story_RequiredFields_ValidationFails()
        {
            var story = new Story();
            var context = new ValidationContext(story);
            var results = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(story, context, results, true);

            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains("Title"));
        }

        [Fact]
        public void Story_ValidData_ValidationPasses()
        {
            var story = new Story
            {
                Title = "Test Story",
                FullText = "This is a test story content.",
                PublishDate = DateTime.Today,
                Synopsis = "Test synopsis"
            };

            var context = new ValidationContext(story);
            var results = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(story, context, results, true);

            Assert.True(isValid);
            Assert.Empty(results);
        }

        [Fact]
        public void Story_TitleTooLong_ValidationFails()
        {
            var story = new Story
            {
                Title = new string('A', 201), // Exceeds 200 char limit
                FullText = "Content"
            };

            var context = new ValidationContext(story);
            var results = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(story, context, results, true);

            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains("Title"));
        }
    }
}