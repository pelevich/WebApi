using System;
using System.Collections.Generic;
using System.Text;

namespace WebApi.Application.serviceFactory
{
    public interface IServiceFactory
    {
        public Task<string> CreateProcessingParsing(byte[] fileData, long fileLight);
    }
}
