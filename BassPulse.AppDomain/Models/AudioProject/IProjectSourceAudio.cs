using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.AppDomain.Models.AudioProject
{
    public interface IProjectSourceAudio
    {
        int Id { get; }

        string FileName { get; }
        string FilePath { get; }
        string WebPath { get; }

        bool HasStem { get; }
        bool HasTab { get; }
    }
}
