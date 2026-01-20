using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace HomeWork5.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        [BindProperty]
        public IFormFile? UploadedFile { get; set; }

        public string Message { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UploadedFile == null || UploadedFile.Length == 0)
            {
                ErrorMessage = "Please select a file to upload.";
                return Page();
            }

            // Check file size (max 5MB)
            var maxSize = 5 * 1024 * 1024; // 5MB in bytes
            if (UploadedFile.Length > maxSize)
            {
                ErrorMessage = $"File size exceeds the maximum allowed size of 5MB. Selected file size: {(UploadedFile.Length / (1024.0 * 1024.0)).ToString("F2")} MB";
                return Page();
            }

            // Check file extension
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(UploadedFile.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                ErrorMessage = $"Invalid file type. Only the following file types are allowed: {string.Join(", ", allowedExtensions)}";
                return Page();
            }

            try
            {
                // Create uploads directory if it doesn't exist
                var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadDir))
                {
                    Directory.CreateDirectory(uploadDir);
                }

                // Generate unique filename to prevent conflicts
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadDir, fileName);

                // Save the file
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await UploadedFile.CopyToAsync(fileStream);
                }

                Message = $"File '{UploadedFile.FileName}' uploaded successfully!";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred while uploading the file: {ex.Message}";
            }

            return Page();
        }
    }
}
