using LiteGL.CommonSet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Word = Microsoft.Office.Interop.Word;

namespace LiteGL.Reports
{
    public class ReportToWord
    {
        /// <summary>
        /// Выгрузка в Word отчета
        /// </summary>
        /// <param name="text">Текст отчета</param>
        public void Upload(string text)
        {
            try
            {
                Common.Routing.SaveToFile(Common.Settings.TEMP_PATH, text);
                OpenFromFile(Common.Settings.TEMP_PATH);
            }
            catch (Exception e)
            {
                throw new ReportException(e, ReportException.not_find_word_error);
            }
        }

        /// <summary>
        /// Загружается приложение Word и пытается открыть файл по пути переданному в параметре
        /// </summary>
        /// <param name="path">Путь к файлу</param>
        public void OpenFromFile(string path)
        {
            _Word = new Word.Application()
            {
                Visible = true
            };
            try
            {
                _Doc = _Word.Documents.Add(path);
                OnTop.Word();
            }
            catch (Exception e)
            {
                _Word.Quit();
                throw new ReportException(e, ReportException.not_find_word_error);
            }
        }

        /// <summary>
        /// Разделитель в шаблоне документа, куда будет вставлятся тело отчета
        /// 2560 alt-x
        /// </summary>
        public const string D_TAB = @"\u9568\'a6";
        
        /// <summary>
        /// Место в документе, куда будет вставлятся прямой расчет
        /// 2561 alt-x
        /// </summary>
        public const string D_RES = @"\u9569\'a6";

        /// <summary>
        /// Место в документе, куда будет вставлятся 1/Прямой расчет
        /// 2562 alt-x
        /// </summary>
        public const string D_1RES = @"\u9570\'a6"; 

        /// <summary>
        /// Место в документе, куда будет вставлятся первое предполагаемое лицо
        /// 2563 alt-x
        /// </summary>
        public const string D_P1 = @"\u9571\'a6";

        /// <summary>
        /// Первый профиль
        /// 2563 alt-x
        /// </summary>
        public const string D_PROFILE_1 = D_P1;

        /// <summary>
        /// Место в документе, куда будет вставлятся второе предполагаемое лицо
        /// 2564 alt-x
        /// </summary>
        public const string D_P2 = @"\u9572\'54";

        /// <summary>
        /// Второй профиль
        /// 2564 alt-x
        /// </summary>
        public const string D_PROFILE_2 = D_P2;

        /// <summary>
        /// Место в документе, куда будет вставлятся известное лицо
        /// 2565 alt-x
        /// </summary>
        public const string D_KNOWN = @"\u9573\'54";

        /// <summary>
        /// Третий профиль
        /// 2565 alt-x
        /// </summary>
        public const string D_PROFILE_3 = D_KNOWN;

        /// <summary>
        /// Место в документе, куда будет вставлятся смесь
        /// 2566 alt-x
        /// </summary>
        public const string D_SMES = @"\u9574\'54";

        /// <summary>
        /// Нулевой профиль
        /// 2566 alt-x
        /// </summary>
        public const string D_PROFILE_0 = D_SMES;

        /// <summary>
        /// Место в документе, куда будет вставлятся отношение вероятностей
        /// 2567 alt-x
        /// </summary>
        public const string D_PP = @"\u9575\'a6";

        /// <summary>
        /// Место в документе, куда будет вставляться третье предполагаемое лицо
        /// 2568 alt-x
        /// </summary>
        public const string D_P3 = @"\u9576\'a6";

        /// <summary>
        /// Четвертый профиль
        /// 2568 alt-x
        /// </summary>
        public const string D_PROFILE_4 = D_P3;

        /// <summary>
        /// Место в документе, куда будет вставлятся обратная гипотеза
        /// 2569 alt-x
        /// </summary>
        public const string D_INVERS = @"\u9577\'a6";

        /// <summary>
        /// Место в документе, куда будут вставляться мутированные локусы
        /// 2552 alt-x
        /// </summary>
        public const string D_MUTANT = @"\u9554\'2d";

        /// <summary>
        /// Место в документе, куда будет вставляться общее количество локусов
        /// 2553 alt-x
        /// </summary>
        public const string D_COUNT_LOCUS_TOTAL = @"\u9555\'e3";

        /// <summary>
        /// Место в документе, куда будет вставляться количество не мутированных локусов
        /// 2554 alt-x
        /// </summary>
        public const string D_NOT_MUTANT_COUNT = @"\u9556\'e3";

        /// <summary>
        /// Место в документе, куда будет вставляться вероятность в процентах
        /// 2555 alt-x
        /// </summary>
        public const string D_PROBABILITY_PERCENT = @"\u9557\'ac";

        #region Fields

        private Word.Application _Word;
        private Word.Document _Doc;
        private readonly object misValue = System.Reflection.Missing.Value;

        private enum RowString { first, row, last }

        #endregion

    }

    public class ToRtf
    {
        public ToRtf(List<string> header, List<List<string>> body = null)
        {
            Count = header.Count;
            Header = header;
            Body = body;
            for (int i = 0; i < Count; i++)
                Width.Add(DefaultWidth);
        }

        /// <summary>
        /// Ширина столбцов по умолчанию
        /// </summary>
        public int DefaultWidth { get; set; } = 1000;

        /// <summary>
        /// Названия столбцов таблицы
        /// </summary>
        public List<string> Header { get; }

        /// <summary>
        /// Количество столбцов в заголовке
        /// </summary>
        public int Count { get; }

        /// <summary>
        /// Тело таблцы
        /// </summary>
        public List<List<string>> Body { get; }

        /// <summary>
        /// Список ширины столбцов заголовка
        /// </summary>
        public List<int> Width { get; } = new List<int>();

        /// <summary>
        /// Итоговая таблица
        /// </summary>
        /// <returns>Строка в формате RTF</returns>
        public string RTF
        {
            get
            {
                StringBuilder sb = new StringBuilder();

                // Заголовок таблицы
                NewRow(sb, Header, true);

                // Тело таблицы
                if (Body != null)
                    for (int i = 0; i < Body.Count; i++)
                        NewRow(sb, Body[i], false);

                return sb.ToString();
            }
        }

        /// <summary>
        /// Устанавливается ширина для каждого столбца
        /// </summary>
        /// <param name="width">Массив содержащий ширины столбцов</param>
        public void SetWidth(List<int> width)
        {
            for (int i = 0; i < width.Count; i++)
                Width[i] = width[i];
        }

        /// <summary>
        /// Возвращает ширину i - ого столбца
        /// </summary>
        /// <param name="i">Идентификатор столбца, ширину которого надо получить</param>
        /// <returns>Ширина i - ого столбца</returns>
        public int GetWidth(int i)
        {
            return Width.Take(i + 1).Aggregate((n, next) => n + next);
        }

        #region Helper and fields

        private const string start = @"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3";
        private string sWidth(int width)
        {
            return $@"\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx{width}";
        }
        private string sName(string name, RowString rowString, bool IsBold)
        {
            switch (rowString)
            {
                case RowString.First:
                    return IsBold ? $@"\pard\intbl\qc\lang1049\b\f0 {name}" : $@"\pard\intbl\qc\lang1049\b\f0 {name}\b0";
                case RowString.Last:
                    return @"\cell\row";
                default:
                    return $@"\cell {name}";
            }
        }
        private void NewRow(StringBuilder sb, List<string> str, bool IsHeader)
        {
            sb.Append(start);
            for (int i = 0; i < Count; i++)
                sb.Append(sWidth(GetWidth(i)));

            for (int i = 0; i < Count; i++)
                if (i == 0)
                    sb.Append(sName(str[i], RowString.First, IsHeader));
                else
                    sb.Append(sName(str[i], RowString.Row, IsHeader));

            sb.Append(sName(String.Empty, RowString.Last, IsHeader));
        }

        private enum RowString { First, Row, Last }

        #endregion
    }

}
