using System.Drawing;
using WebApplication4.Models;

namespace WebApplication4.Utilities.Extensions
{
    public static class MyValidator
    {
        public static bool ValidateType(this IFormFile  formFile, string type)
        {
            if(formFile.ContentType.Contains(type))
            {
                return true;
            }
            return false;
        }
        public static bool ValidateSize(this IFormFile formFile, FileSizes fileSizes , int size)
        {
            switch (fileSizes)
            {
                case FileSizes.Kb:
                    return formFile.Length > size * 1024;
                    
                case FileSizes.Mb:
                    return formFile.Length > size * 1024 *1024;
                    
                case FileSizes.Gb:
                    return formFile.Length > size * 1024 * 1024 *1024;
                

            }
            return false;
        }
        public async static Task<string> CreateFile(this IFormFile formFile, params string[] roots )
        {
            string fileName = String.Concat(Guid.NewGuid().ToString(), formFile.FileName);

            string path = string.Empty;
            for(int i=0; i<roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, fileName);
            using(FileStream fileStream=new(path, FileMode.Create))
            {
                await formFile.CopyToAsync(fileStream);
            }
           return path;
        }
     
    }
}
