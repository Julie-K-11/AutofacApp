using AutofacApp.Abstract;

namespace AutofacApp.Services
{
    public class FileOutputWriter : IOutputWriter
    {
        private readonly string _filePath;

        public FileOutputWriter(string filePath)
        {
            _filePath = filePath;
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        }

        public async Task WriteAsync(string content)
        {
            await File.AppendAllTextAsync(_filePath, content + Environment.NewLine);
        }

        public async Task<string> ReadAsync()
        {
            if (File.Exists(_filePath))
            {
                return await File.ReadAllTextAsync(_filePath);
            }
            return string.Empty;
        }
    }
}
