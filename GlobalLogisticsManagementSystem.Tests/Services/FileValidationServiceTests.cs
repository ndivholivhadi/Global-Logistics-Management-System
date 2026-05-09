using System;
using System.Collections.Generic;
using System.Text;
using GlobalLogisticsManagementSystem.Services;

namespace GlobalLogisticsManagementSystem.Tests.Services
{
    public class FileValidationServiceTests
    {
        private readonly FileValidationService _service;

        public FileValidationServiceTests()
        {
            _service = new FileValidationService();
        }

        [Fact]
        public void IsPdfFile_PdfFile_ReturnsTrue()
        {
            var result = _service.IsPdfFile("contract.pdf");

            Assert.True(result);
        }

        [Fact]
        public void IsPdfFile_ExeFile_ReturnsFalse()
        {
            var result = _service.IsPdfFile("virus.exe");

            Assert.False(result);
        }

        [Fact]
        public void IsPdfFile_NullFile_ReturnsFalse()
        {
            var result = _service.IsPdfFile(null);

            Assert.False(result);
        }
    }
}
