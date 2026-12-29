using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace BodyTracker.Services.Cronometer
{

        public record DownloadResult(int StatusCode, string StatusText, string StatusMessage) : IDownlaodResult;

}
