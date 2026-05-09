namespace GlobalLogisticsManagementSystem.Services
{
    public class FileValidationService
    {
        public bool IsPdfFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            return Path.GetExtension(fileName)
                .Equals(".pdf", StringComparison.OrdinalIgnoreCase);
        }
    }
}