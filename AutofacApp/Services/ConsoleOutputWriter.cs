using AutofacApp.Abstract;

namespace AutofacApp.Services
{
    public class ConsoleOutputWriter : IOutputWriter
    {
        public Task WriteAsync(string content)
        {
            Console.WriteLine(content);
            return Task.CompletedTask;
        }

        public Task<string> ReadAsync()
        {
            return Task.FromResult(Console.ReadLine() ?? string.Empty);
        }
    }
}
