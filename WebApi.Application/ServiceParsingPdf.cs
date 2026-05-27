using WebApi.Domain;

namespace WebApi.Application
{
    public class ServiceParsingPdf
    {
        public async Task<string> proccessing(byte[] fileData, long fileLight, int number_pipe)
        {
            return await PipeFileRepository.processing(fileData, fileLight, number_pipe);
        }
    }
}
