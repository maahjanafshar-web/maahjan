using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;

using System;
using System.IO;

namespace EfCoreSetUp1618.Tools
{
    public static class FileTool
    {
        public static string SaveFile(IFormFile file, string FolderName)
        {
            var path = Path.Combine("C:\\Users\\Surface\\Desktop\\goljam\\maahjan-progect\\Koosha" + @"\wwwroot" + @$"\{FolderName}\");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }


            string SaveName = Guid.NewGuid().ToString() + file.FileName.Trim().ToLower();

            var Link = $"https://localhost:44382/{FolderName}/{SaveName}";


            var filepath = new PhysicalFileProvider(Path.Combine("C:\\Users\\Surface\\Desktop\\goljam\\maahjan-progect\\Koosha", "wwwroot", FolderName)).Root + $@"\{SaveName}";
            using (FileStream fs = File.Create(filepath))
            {
                file.CopyTo(fs);
                fs.Flush();
            }

            return Link;
        }

    }
}
