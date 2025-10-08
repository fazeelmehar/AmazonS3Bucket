using Amazon;
using Amazon.S3;
using Microsoft.AspNetCore.Mvc;

namespace AmazonS3Bucket.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AmazonS3Controller : ControllerBase
    {
        
        private readonly ILogger<AmazonS3Controller> _logger;
        private readonly string _bucketName;
        private readonly IAmazonS3 _awsS3Client;

        public AmazonS3Controller(ILogger<AmazonS3Controller> logger)
        {
            _logger = logger;
            //_bucketName = bucketName;
            _awsS3Client = new AmazonS3Client("AKIA6GBMDS3YHICA3JEE", "Vd95YbbLNz03Hyn/xvqk4I/0WspBG9I3XSE+hitL", RegionEndpoint.GetBySystemName("us-west-2"));

        }

        [HttpGet]

        public async Task<IActionResult> GetAllBuckets()
        {
            var data = await _awsS3Client.ListBucketsAsync();
            return Ok(data.Buckets);
        }
    }
}
