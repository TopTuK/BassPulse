using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.AppDomain.Models.AudioStem
{
    public enum ExtractingStemState : byte
    {
        None = 0,
        ExtractingInProgress = 1,
        ExtractingSuccess = 2,
        ExtractingError = 3,
    }
}
