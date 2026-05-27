using System;
using System.Collections.Generic;
using System.Text;

namespace WebApi.Application.serviceFactory
{
    public class serviceFactoryForPDF : IServiceFactory
    {
        private int count_pipe = 1;

        // <summary>
        // Вызывает нужный метод из слоя repository
        // </summary>
        // <param name="fileData">бинарник файла pdf</param>
        // <param name="fileLight">размер файла pdf</param>
        // <returns>название файла + спаршеные данные</returns>
        public async Task<string> CreateProcessingParsing(byte[] fileData, long fileLight)
        {
            ServiceParsingPdf temp_obj = new ServiceParsingPdf();

            return await temp_obj.proccessing(fileData, fileLight, count_pipe++);
        }
    }
}
