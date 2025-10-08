
using Amazon.S3;

namespace AmazonS3Bucket.Service
{
    public class Aws3Services : IAws3Services
    {

        public Task<bool> DeleteFileAsync(string fileName, string versionId = "")
        {
            throw new NotImplementedException();
        }

        public Task<byte[]> DownloadFileAsync(string file)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UploadFileAsync(IFormFile file)
        {
            throw new NotImplementedException();
        }
    }
}
