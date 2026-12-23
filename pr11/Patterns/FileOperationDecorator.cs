using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace pr11.Patterns
{
    public class FileOperationDecorator : IFileOperation
    {
        private IFileOperation _inner;
        private string _logPath;

        public FileOperationDecorator(IFileOperation inner, string logPath)
        {
            _inner = inner;
            _logPath = logPath;
        }

        public OperationResult Execute(string sourceFile, string targetFolder, string newName)
        {
            OperationResult result = _inner.Execute(sourceFile, targetFolder, newName);
            try
            {
                string logFolder = Path.GetDirectoryName(_logPath);
                if (!string.IsNullOrEmpty(logFolder) && !Directory.Exists(logFolder))
                {
                    Directory.CreateDirectory(logFolder);
                }

                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + (result.Success ? "ок" : "ошибка") + " | " + result.Message + Environment.NewLine;
                File.AppendAllText(_logPath, line);
                result.LogWritten = true;
            }
            catch (Exception ex)
            {
                result.LogWritten = false;
                result.Message = result.Message + " (журнал не записан: " + ex.Message + ")";
            }
            return result;
        }
    }
}
