using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr11.Patterns
{
    public interface IFileOperation
    {
        OperationResult Execute(string sourceFile, string targetFolder, string newName);
    }
}
