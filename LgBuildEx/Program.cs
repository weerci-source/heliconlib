using System;

namespace LGBuild
{
    class Program
    {
        static void Main(string[] args)
        {
            Ini ini = Ini.Get;

            Console.WriteLine("Clear output directory");
            Common.ClearDirectory(Ini.OutDir);
            Common.ClearDirectory(Ini.OutDirTrial);
            Common.ClearDirectory(Ini.OutDirRelease);

            try
            {
                
                //Console.WriteLine("Устанавливается очередная версия программы");
                //Common.SetVersion();

                //Console.WriteLine("Устанавливается время окночания триального периода");
                //Common.SetTrialDate(Ini.Get.TrialData);

                //Console.WriteLine("Компилируется Trial версия");
                //CompileProject.Trial();
                //Console.WriteLine("Компилируется Release версия");
                //CompileProject.Release();

                //Console.WriteLine("Файлы копируются в итоговую директорию");
                //Common.CopyProjectFile();

                //Console.WriteLine("Дотфускация тральной версии");
                //CompileProject.DotfuscateTrial();

                //Console.WriteLine("Дотфускация релизной версии");
                //CompileProject.DotfuscateRelease();

                Console.WriteLine("База данных шифруется и в базе сохраняется hash exe-шника");
                Common.EncryptDbAndCrc();

                //Console.WriteLine("Программа добавляется в архив");
                //Common.AddToZip();
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message + "\r\n");
            }
            finally
            {
                Console.WriteLine("Сохраняется Ini-файл");
                Ini.Save(ini);
                Console.WriteLine("Построение релизной и тиальной версии завершено. Press any key.");
                Console.ReadLine();
            }

        }
    }
}
