using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BodyTracker.Services.Cronometer
{
    public interface IDownlaodResult
    {
        public int StatusCode { get;}
        public string StatusText { get; }
        public string StatusMessage { get; }
    }
}
