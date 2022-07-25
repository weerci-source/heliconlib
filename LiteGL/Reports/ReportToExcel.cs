using LiteGL.CommonSet;
using LiteGL.Compute;
using System;
using System.Linq;
using Excel = Microsoft.Office.Interop.Excel;

namespace MegaC.Reports
{
    public class ReportToExcel
    {
        
        /// <summary>
        /// Выгрузка в документ Excel
        /// </summary>
        /// <param name="selectColum">Список столбцов отчета</param>
        /// <param name="selectRow">Список строк отета</param>
        /// <param name="body">Тело отчета</param>
        public void Upload(string[] selectColum, string[] selectRow, string[,] body)
        {
            try
            {
                _Excel = new Excel.Application
                {
                    Visible = false
                };
                try
                {
                    _Book = _Excel.Workbooks.Add(Common.Settings.TEMP_PATH);
                }
                catch (Exception e)
                {
                    throw new ReportException(e, ReportException.not_find_excel_error);
                }


                Excel.Worksheet sh = _Excel.Sheets[1];

                // Размещаем тело отчета
                if (body != null)
                {
                    Excel.Range item = _Excel.Sheets[1].UsedRange.Find("~b", misValue, Excel.XlFindLookIn.xlValues, misValue,
                        misValue, misValue, misValue, misValue, misValue); ;
                    if (item != null)
                    {
                        Excel.Range range = sh.Range[sh.Cells[item.Row, item.Column], sh.Cells[body.GetLength(0) + item.Row - 1, body.GetLength(1) + item.Column - 1]];
                        range.Value2 = body;
                    }
                }

                // Если есть выделенный столбец размещаем столбец
                if (selectColum != null)
                {
                    Excel.Range item = _Excel.Sheets[1].UsedRange.Find("~c", misValue, Excel.XlFindLookIn.xlValues, misValue,
                        misValue, misValue, misValue, misValue, misValue); ;
                    if (item != null)
                    {
                        Excel.Range range = sh.Range[sh.Cells[item.Row, item.Column], sh.Cells[item.Row + selectColum.Length - 1, item.Column]];
                        range.Value2 = to2d(selectColum);
                    }
                }

                // Если есть выделанная строка размещаем строку
                if (selectRow != null)
                {
                    Excel.Range item = _Excel.Sheets[1].UsedRange.Find("~r", misValue, Excel.XlFindLookIn.xlValues, misValue,
                        misValue, misValue, misValue, misValue, misValue);
                    if (item != null)
                    {
                        Excel.Range range = sh.Range[sh.Cells[item.Row, item.Column], sh.Cells[item.Row, item.Column + selectRow.Length - 1]];
                        range.Value2 = selectRow;
                    }
                }
                else
                {
                    Excel.Range item = _Excel.Sheets[1].UsedRange.Find("~r", misValue, Excel.XlFindLookIn.xlValues, misValue,
                        misValue, misValue, misValue, misValue, misValue);
                    if (item != null)
                        item.Clear();
                }

                _Excel.Visible = true;
                OnTop.Excel();

                DisconnectExcel();
            }
            catch (Exception e)
            {
                _Excel.Quit();
                throw new ReportException(e);
            }
        }

        /// <summary>
        /// Запускает приложение Excel из файла
        /// </summary>
        /// <param name="path">Путь к файлу с приложением Excel</param>
        public void OpenFromFile(string path)
        {
            _Excel = new Excel.Application() { Visible = true };
            try
            {
                _Book = _Excel.Workbooks.Add(path);
                OnTop.Excel();
                DisconnectExcel();
            }
            catch (Exception e)
            {
                _Excel.Quit();
                throw new ReportException(e, ReportException.not_find_word_error);
            }
        }

        #region Fields and Helper

        public static void DisconnectExcel()
        {
            if (_Excel != null)
            {
                _Excel.ScreenUpdating = true;

                if (!_Excel.Interactive)
                    _Excel.Interactive = true;

                _Excel.UserControl = true;
                if (_Excel.Workbooks.Count == 0)
                    _Excel.Quit();
                else
                {
                    if (!_Excel.Visible) _Excel.Visible = true;
                    _Excel.ActiveWorkbook.Saved = true;
                }
                _Excel = null;
                GC.GetTotalMemory(true);
            }
        }
        private string[,] to2d(string[] selectColum)
        {
            string[,] outArray = new string[selectColum.Count(), 1];
            int i = 0;
            foreach (var item in selectColum)
            {
                outArray[i, 0] = item;
                i++;
            }
            return outArray;
        }

        private static Excel.Application _Excel;
        private static Excel.Workbook _Book;
        private readonly object misValue = System.Reflection.Missing.Value;

        #endregion
    }
}

