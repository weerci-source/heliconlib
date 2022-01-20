using System;
using System.Collections.Generic;
using System.IO;

namespace Build
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string>();
            if (args.Length == 0)
                list.Add("");
            else
                list.Add(args[0]);

            try
            {
                switch (list[0].ToLower())
                {
                    case "decript":
                        Console.WriteLine("База данных разархивируется.");

                        Common.DecriptDb(Common.Init("setting.ini"));

                        Console.WriteLine("Дешифровка базы данных прошла успешно. Press any key.");

                        break;
                    default:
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
                        break;
                }
            }
            catch (Exception err)
            {
                Console.WriteLine("Работа завершена с ошибками:");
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
