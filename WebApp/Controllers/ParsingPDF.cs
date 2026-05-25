using Microsoft.AspNetCore.Mvc;
using WebApi.Application.serviceFactory;

namespace WebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ParsingPDF : ControllerBase
    {
        //Получаем файл, создаем бинарник, обрабатываем для этого используем фабрику
        [HttpPost("upload")]
        public async Task<IActionResult> UploadPdf(IFormFile file)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            byte[] fileData = memoryStream.ToArray();
            
            IServiceFactory _creator = new serviceFactoryForPDF();
            string result = await _creator.CreateProcessingParsing(fileData, file.Length);

            return Ok(new
            {
                message = "все четенько",
                fileName = file.FileName,
                size = file.Length,
                arg1 = result.Split(' ')[0],
                arg2 = result.Split(' ')[1]
            });
        }
    }
}
