using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace pr11.Patterns
{
    public class SimpleFileOperation : IFileOperation
    {
        public OperationResult Execute(string sourceFile, string targetFolder, string newName)
        {
            OperationResult result = new OperationResult();

            try
            {
                if (string.IsNullOrWhiteSpace(sourceFile) || !File.Exists(sourceFile))
                {
                    result.Success = false;
                    result.Message = "Исходный файл не найден.";
                    return result;
                }

                if (string.IsNullOrWhiteSpace(targetFolder))
                {
                    result.Success = false;
                    result.Message = "Папка назначения не выбрана.";
                    return result;
                }

                if (string.IsNullOrWhiteSpace(newName))
                {
                    result.Success = false;
                    result.Message = "Не указано имя копии.";
                    return result;
                }

                if (!Directory.Exists(targetFolder))
                {
                    Directory.CreateDirectory(targetFolder);
                }

                string targetPath = Path.Combine(targetFolder, newName);
                File.Copy(sourceFile, targetPath, true);

                result.Success = true;
                result.TargetPath = targetPath;
                result.Message = "Файл скопирован: " + targetPath;
                return result;
            }
            catch (UnauthorizedAccessException)
            {
                result.Success = false;
                result.Message = "Нет прав на запись в папку назначения.";
                return result;
            }
            catch (IOException ex)
            {
                result.Success = false;
                result.Message = "Ошибка ввода-вывода: " + ex.Message;
                return result;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Ошибка: " + ex.Message;
                return result;
            }
        }
    }
}
