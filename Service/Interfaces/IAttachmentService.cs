namespace MVC_02.Service.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream streamFile, string fileName,string FolderName, CancellationToken ct = default);
        bool Delete(string fileName, string foldeName, CancellationToken ct = default);
        (Stream stream, string contentType)? GetFile(string fileName, string FolderName);
    }
}
