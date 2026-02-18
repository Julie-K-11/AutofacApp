using System.Text;
using AutofacApp.Abstract;

namespace AutofacApp.Services
{
    public class StringOutputWriter : IOutputWriter
    {
        private readonly StringBuilder _output = new();

        public Task WriteAsync(string content)
        {
            _output.AppendLine(content);
            return Task.CompletedTask;
        }

        public Task<string> ReadAsync()
        {
            return Task.FromResult(_output.ToString());
        }

        public string GetOutput() => _output.ToString();
    }
}
