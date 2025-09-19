using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainInterfaces.Stem
{
    public interface IStemGrain : IGrainWithGuidKey
    {
        Task<Guid> StartExtractBassStem(string fileName, string filePath, string webRootPath);
        Task SetBassStem(string taskId,string fileName, string filePath, string webPath);
        Task SetErrorState(string taskId, string errorMessage);

        Task<StemState> GetStemState();
    }
}
