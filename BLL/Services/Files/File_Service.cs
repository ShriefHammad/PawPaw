using Core.Interfaces;
using Microsoft.AspNetCore.Hosting;

namespace BLL.Services.Files
{
    public class File_Service : IFile_Service
    {
        private readonly IWebHostEnvironment _env;
        private const string Public_Root = "uploads";

        public File_Service(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> Save_Async(Stream content, string fileName, string subFolder)
        {
            var web_Root = _env.WebRootPath;
            if (string.IsNullOrEmpty(web_Root))
                web_Root = Path.Combine(_env.ContentRootPath, "wwwroot");

            var folder_Path = Path.Combine(web_Root, Public_Root, subFolder);
            Directory.CreateDirectory(folder_Path);

            var extension = Path.GetExtension(fileName);
            var unique_Name = $"{Guid.NewGuid():N}{extension}";
            var full_Path = Path.Combine(folder_Path, unique_Name);

            await using (var fs = new FileStream(full_Path, FileMode.Create, FileAccess.Write))
            {
                await content.CopyToAsync(fs);
            }

            return $"/{Public_Root}/{subFolder}/{unique_Name}".Replace("\\", "/");
        }

        public void Delete(string? publicUrl)
        {
            if (string.IsNullOrWhiteSpace(publicUrl)) return;

            var web_Root = _env.WebRootPath;
            if (string.IsNullOrEmpty(web_Root))
                web_Root = Path.Combine(_env.ContentRootPath, "wwwroot");

            var relative = publicUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var full_Path = Path.Combine(web_Root, relative);

            if (File.Exists(full_Path))
            {
                try { File.Delete(full_Path); }
                catch { /* swallow \u2014 deletion is best-effort */ }
            }
        }
    }
}
