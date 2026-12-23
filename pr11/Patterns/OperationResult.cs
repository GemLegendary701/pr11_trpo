using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11.Patterns
{
    public class OperationResult
    {
        public string Message { get; set; }
        public string TargetPath { get; set; }
        public bool Success { get; set; }
        public bool LogWritten { get; set; }
    }
}