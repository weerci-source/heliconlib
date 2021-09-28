1. Решение располагается по пути c:\temp\helicon
2. Должна быть установлена visual studio 2019 
3. Построени прграммы запускается файлом C:\temp\helicon\Build\bin\Debug\Build.exe, файл использует настройки из файла C:\temp\helicon\Build\bin\Debug\setting.ini 
 В зависимости от устнаовленной версии visual studio необходимо поменять строку в файле setting.ini:

PathMSBuild;C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\MSBuild.exe  - если Enterprise
PathMSBuild;C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe - если Community
4. После построения по пути C:\temp\helicon\out создается каталог с программой build и архив с названием версии программы.