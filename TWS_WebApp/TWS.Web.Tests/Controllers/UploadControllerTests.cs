using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TWS.Web.Areas.Admin.Controllers;
using TWS.Web.Services;
using Xunit;

namespace TWS.Web.Tests.Controllers
{
    public class UploadControllerTests
    {
        private readonly Mock<IFileStorageService> _storageMock;
        private readonly Mock<ILogger<UploadController>> _loggerMock;
        private readonly UploadController _controller;

        public UploadControllerTests()
        {
            _storageMock = new Mock<IFileStorageService>();
            _loggerMock = new Mock<ILogger<UploadController>>();
            _controller = new UploadController(_storageMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task UploadFile_RejectsNullFile()
        {
            var result = await _controller.UploadFile(null!, "image");
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("No file provided", badRequest.Value.ToString());
        }

        [Fact]
        public async Task UploadFile_RejectsInvalidImageType()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("test.exe");
            fileMock.Setup(f => f.ContentType).Returns("application/exe");
            fileMock.Setup(f => f.Length).Returns(1000);

            var result = await _controller.UploadFile(fileMock.Object, "image");
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Invalid image file type", badRequest.Value.ToString());
        }

        [Fact]
        public async Task UploadFile_RejectsOversizedFile()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("test.jpg");
            fileMock.Setup(f => f.ContentType).Returns("image/jpeg");
            fileMock.Setup(f => f.Length).Returns(7 * 1024 * 1024); // 7MB

            var result = await _controller.UploadFile(fileMock.Object, "image");
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("exceeds the limit", badRequest.Value.ToString());
        }

        [Fact]
        public async Task UploadFile_ValidatesImageMagicBytes()
        {
            var fileMock = new Mock<IFormFile>();
            var stream = new MemoryStream(new byte[] { 0x00, 0x00, 0x00, 0x00 }); // Invalid JPEG
            fileMock.Setup(f => f.FileName).Returns("test.jpg");
            fileMock.Setup(f => f.ContentType).Returns("image/jpeg");
            fileMock.Setup(f => f.Length).Returns(1000);
            fileMock.Setup(f => f.OpenReadStream()).Returns(stream);

            var result = await _controller.UploadFile(fileMock.Object, "image");
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("Invalid image file format", badRequest.Value.ToString());
        }
    }
}