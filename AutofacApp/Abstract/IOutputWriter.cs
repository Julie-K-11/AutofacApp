namespace AutofacApp.Abstract
{
    public interface IOutputWriter
    {
        Task WriteAsync(string content);
        Task<string> ReadAsync();
    }
}
