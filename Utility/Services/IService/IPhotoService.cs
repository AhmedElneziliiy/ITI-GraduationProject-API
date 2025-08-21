using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;


namespace Utility.Services.IService
{
    public interface IPhotoService
    {
        Task<ImageUploadResult> AddPhotoAsync(IFormFile file);
        Task<DeletionResult> DeletePhotoAsync (string publicId);

    }
}
