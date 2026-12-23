using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace pr11.Patterns
{
    public class FileOperationFacade
    {
        public string LogPath { get; set; }

        public FileOperationFacade()
        {
            LogPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "logs", "operations.log");
        }

        public OperationResult MovePreparedCopy(string sourceFile, string targetFolder, string newName, bool useLog)
        {
            if (string.IsNullOrWhiteSpace(sourceFile) || !File.Exists(sourceFile))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "Исходный файл не найден."
                };
            }

            if (string.IsNullOrWhiteSpace(targetFolder))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "Папка назначения не выбрана."
                };
            }

            if (string.IsNullOrWhiteSpace(newName))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = "Не указано имя копии."
                };
            }

            IFileOperation operation = new SimpleFileOperation();

            if (useLog)
            {
                operation = new FileOperationDecorator(operation, LogPath);
            }
            return operation.Execute(sourceFile, targetFolder, newName);
        }
    }
}
