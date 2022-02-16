using System;
using System.IO;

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
                CreateOutDris(set, "trial");
                CreateOutDris(set, string.Empty);

                Console.WriteLine("Устанавливается очередная версия программы");
                Common.SetVersion(set);

                Console.WriteLine("Устанавливается ключ доступа к базе");
                Common.SetKey(set);

                Console.WriteLine("Устанавливается время окночания триального периода");
                Common.SetTrialDate(set);

                Console.WriteLine("Компилируется Release версия");
                Common.Compile(set, string.Empty);
                Console.WriteLine("Компилируется Trial версия");
                Common.Compile(set, "trial");

                Console.WriteLine("Файлы копируются в итоговую директорию");
                Common.CopyProjectFile(set, string.Empty);
                Common.CopyProjectFile(set, "trial");

                Console.WriteLine("База данных шифруется и в базе сохраняется hash exe-шника");
                Common.EncryptDbAndCrc(set, string.Empty);
                Common.EncryptDbAndCrc(set, "trial");

                Console.WriteLine("Программа добавляется в архив");
                Common.AddToZip(set, string.Empty);
                Common.AddToZip(set, "trial");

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

        private static void CreateOutDris(Common set, string option)
        {
            string outDir = option == "" ? set.OutDirR : set.OutDirT;
            if (Directory.Exists(outDir))
                Directory.Delete(outDir, true);
            Directory.CreateDirectory(outDir);
            DirectoryInfo d = new DirectoryInfo(set.OutZip);
            foreach (FileInfo file in d.GetFiles())
                file.Delete();

        }
    }
}
