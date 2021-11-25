using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Build
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Load settings from file setting.ini");
                Common set = Common.Init("setting.ini");

                Console.WriteLine("Clear output directory");
                if (Directory.Exists(set.OutDir))
                    Directory.Delete(set.OutDir, true);
                DirectoryInfo di = Directory.CreateDirectory(set.OutDir);
                Directory.CreateDirectory($"{di.FullName}\\plugs");

                Console.WriteLine("Устанавливается очередная версия программы");
                Common.SetVersion(set);

                Console.WriteLine("Устанавливается ключ доступа к базе");
                Common.SetKey(set);

                Console.WriteLine("Компилируется Release версия");
                Common.Compile(set);

                Console.WriteLine("Файлы копируются в итоговую директорию");
                Common.CopyProjectFile(set);

                Console.WriteLine("База данных шифруется и в базе сохраняется hash exe-шника");
                Common.EncryptDbAndCrc(set);

                Console.WriteLine("Программа добавляется в архив");
                Common.AddToZip(set);

                Console.WriteLine("Построение завершено успешно. Press any key.");
            }
            catch (Exception err)
            {
                Console.WriteLine("Построение завершено с ошибками:");
                Console.WriteLine(err.Message + "\r\n" + err.StackTrace);
                Console.WriteLine("Press any key");
            }
            finally
            {
                Console.ReadLine();
            }

        }
    }
}
