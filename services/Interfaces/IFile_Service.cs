namespace Core.Interfaces
{
    public interface IFile_Service
    {
        /// <summary>
        /// Saves a stream to the given sub-folder under wwwroot/uploads
        /// and returns the public URL (e.g. "/uploads/posts/{guid}.jpg").
        /// </summary>
        Task<string> Save_Async(Stream content, string fileName, string subFolder);

        /// <summary>Deletes a file by its public URL. Safe to call with null/missing files.</summary>
        void Delete(string? publicUrl);
    }
}
