using LiteGL.CommonSet;
using LiteGL.Compute;
using LiteGL.Data;
using LiteGL.Model;
using LiteGL.Reports;
using LiteGL.Research;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Input;
using static LiteGL.Reports.ReportToWord;

namespace MegaC.Reports
{
    /// <summary>
    /// Класс содержит шаблоны для выгрузки отчетов в Excel и Word
    /// </summary>
    public class ReportTemplates
    {
        #region Excel reports

        /// <summary>
        /// Выгружается в Excel отчет по прямой идентификации
        /// </summary>
        /// <param name="profile">Профиль для получения отчета</param>
        public void DirectIdentityToExcel(Profile profile)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                // Для расчета выбираем только расчетные локусы и те, у которых есть аллели
                var locuses = profile.Locuses.Where(n => n.AllowCalc && n.Id != 0 && n.Allelies.Count() > 0).LocusOrderEx();

                string[,] reportBody = new string[locuses.Count() + 3, 4];
                List<double> result = new List<double>();

                int i = 0;
                foreach (Locus item in locuses)
                {
                    reportBody[i, 0] = item.Name;
                    try
                    {
                        reportBody[i, 1] = (item.Allelies.Select(n => $"P{n.Name}={n.Freq}").Aggregate((n, next) => n + "; " + next));
                    }
                    catch (Exception e)
                    {
                        throw new ReportException(e, ReportException.not_find_allele_in_locus_error);
                    }
                    if (item.Allelies.Count == 1)
                    {
                        Allele allele = item.Allelies.FirstOrDefault();
                        reportBody[i, 2] = $"P{allele.Name} * P{allele.Name}";
                        reportBody[i, 3] = (allele.Freq * allele.Freq).ToString("E3");
                        result.Add(allele.Freq * allele.Freq);
                    }
                    else
                    {
                        Allele allele1 = item.Allelies.FirstOrDefault();
                        Allele allele2 = item.Allelies.LastOrDefault();
                        reportBody[i, 2] = $"2 * (P{allele1.Name} * P{allele2.Name})";
                        reportBody[i, 3] = (2 * allele1.Freq * allele2.Freq).ToString("E3");
                        result.Add(2 * allele1.Freq * allele2.Freq);
                    }
                    i++;
                }
                reportBody[locuses.Count(), 0] = Common.Res.CompareWindow_Total;
                reportBody[locuses.Count(), 3] = result.Aggregate((n, next) => n * next).ToString("E3");

                reportBody[locuses.Count() + 2, 0] = Common.Res.CompareWindow_Inverse;
                reportBody[locuses.Count() + 2, 3] = (1 / result.Aggregate((n, next) => n * next)).ToString("E3");

                // Выгружаем полученный отчет
                SaveExcelTemplateToFile(Settings.ToExcel(NC.direct));
                new ReportToExcel().Upload(null, null, reportBody);
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// Выгрузка локусов в Excel
        /// </summary>
        /// <param name="locuses">Список локусов</param>
        public void LocusToExcel(IEnumerable<Locus> locuses)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                string[,] body = new string[locuses.Count(), locuses.Select(n => n.Allelies.Count()).Max()];

                int i = 0;
                foreach (var l in locuses)
                {
                    int j = 0;
                    foreach (var item in l.Allelies.OrderBy(n => n.Ord))
                        body[i, j++] = $"{item.Name} = {item.Freq}";
                    i++;
                }

                // string[] columns = new string[] { "Локусы", "Аллели и их частоты" };
                string[] rows = locuses.Select(n => n.Name).ToArray();

                //byte[] b = File.ReadAllBytes(@"C:\temp\Книга1.xlsx");
                //Fb.Dictionary.SaveReportToDb(Settings.ToExcel(NC.clear), Convert.ToBase64String(b));

                SaveExcelTemplateToFile(Settings.ToExcel(NC.genetable));

                new ReportToExcel().Upload(rows, null, body);
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }


        /// <summary>
        /// В Excel выгружается таблица генотипов
        /// </summary>
        /// <param name="profiles"></param>
        public void GeneTableToExcel(Profile[] profiles)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                GenTableBuild(profiles, out string[] reportColumn, out string[] reportRow, out string[,] reportBody);

                // Выгружаем полученный отчет
                SaveExcelTemplateToFile(Settings.ToExcel(NC.genetable));
                new ReportToExcel().Upload(reportColumn, reportRow, reportBody);
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// В Excel выгружается заключение о степени родства
        /// </summary>
        /// <param name="list"></param>
        /// <param name="method">Метод расчета родства:
        /// 1. Только ребенок
        /// 2. Ребенок и один предполагаемый родитель
        /// 3. Ребенок и два предполагаемых родителя
        /// 4. Ребенок одни известный и один предполагаемый родитель
        /// </param>
        public void RecognationToExcel(List<CognationPresenter> list, NC nc)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {

                string[] reportColumn = list.Select(n => n.LocusName).Union(new List<string>() { "", Common.Res.CompareWindow_Inverse }).ToArray();

                List<string> headers = new List<string>();
                switch (nc)
                {
                    case NC.cognition_s:
                        headers.Add(Common.Res.CompareWindow_Child);
                        headers.Add(Common.Res.CompareWindow_ParentFirst);
                        headers.Add(Common.Res.CompareWindow_FreqAllele);
                        headers.Add(Common.Res.CompareWindow_Formula);
                        headers.Add(Common.Res.CompareWindow_Result);
                        break;
                    case NC.cognition_ss:
                    case NC.cognition_ks:
                        headers.Add(Common.Res.CompareWindow_Child);
                        headers.Add(Common.Res.CompareWindow_ParentFirst);
                        headers.Add(Common.Res.CompareWindow_ParentSecond);
                        headers.Add(Common.Res.CompareWindow_FreqAllele);
                        headers.Add(Common.Res.CompareWindow_Formula);
                        headers.Add(Common.Res.CompareWindow_Result);
                        break;
                    default:
                        DirectIdentityToExcel(list[0]?.ChildProfile);
                        return;
                }
                string[,] reportBody = new string[reportColumn.Length + 1, headers.Count()];

                int i = 0;
                foreach (CognationPresenter l in list)
                {

                    if (l.Child != null)
                        if (l.Child.Count == 1)
                            reportBody[i, 0] = $"{l.Child[0].Name}; {l.Child[0].Name}";
                        else
                            reportBody[i, 0] = $"{l.Child[0].Name}; {l.Child[1].Name}";

                    switch (nc)
                    {
                        case NC.cognition_s:
                            if (l.FirstParents != null)
                                if (l.FirstParents.Count == 1)
                                    reportBody[i, 1] = $"{l.FirstParents[0].Name}; {l.FirstParents[0].Name}";
                                else
                                    reportBody[i, 1] = $"{l.FirstParents[0].Name}; {l.FirstParents[1].Name}";
                            reportBody[i, 2] = l.FreqEqualAlleliesE ?? "";
                            reportBody[i, 3] = l.DirectFE ?? "";
                            reportBody[i, 4] = l.DirectR.ToString("E3");
                            break;
                        case NC.cognition_ss:
                        case NC.cognition_ks:
                            if (l.FirstParents != null)
                                if (l.FirstParents.Count == 1)
                                    reportBody[i, 1] = $"{l.FirstParents[0].Name}; {l.FirstParents[0].Name}";
                                else
                                    reportBody[i, 1] = $"{l.FirstParents[0].Name}; {l.FirstParents[1].Name}";
                            if (l.SecondParents != null)
                                if (l.SecondParents.Count == 1)
                                    reportBody[i, 2] = $"{l.SecondParents[0].Name}; {l.SecondParents[0].Name}";
                                else
                                    reportBody[i, 2] = $"{l.SecondParents[0].Name}; {l.SecondParents[1].Name}";
                            reportBody[i, 3] = l.FreqEqualAlleliesE ?? "";
                            reportBody[i, 4] = l.DirectFE ?? "";
                            reportBody[i, 5] = l.DirectR.ToString("E3");
                            break;
                        default:
                            break;
                    }
                    i++;
                }
                if (nc == NC.cognition_s)
                    reportBody[list.Count() + 1, 4] = list[list.Count() - 1].DirectRR.ToString("E3");
                else
                    reportBody[list.Count() + 1, 5] = list[list.Count() - 1].DirectRR.ToString("E3");

                SaveExcelTemplateToFile(Settings.ToExcel(nc));
                new ReportToExcel().Upload(reportColumn, headers.ToArray(), reportBody);
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// В Excel выводится шаблон из базы данных
        /// </summary>
        /// <param name="nameReport">Имя шаблона</param>
        public void ShowExcelReport(NC nc)
        {
            SaveExcelTemplateToFile(Settings.ToExcel(nc));
            _ReportToExcel.OpenFromFile(Common.Settings.TEMP_PATH);
        }

        /// <summary>
        /// В Excel выводится шаблон из базы данных
        /// </summary>
        /// <param name="nameReport">Имя шаблона</param>
        public void ShowExcelReportEx(string name)
        {
            SaveExcelTemplateToFile(name);
            _ReportToExcel.OpenFromFile(Common.Settings.TEMP_PATH);
        }

        #endregion

        #region Word reports

        /// <summary>
        /// В Word выгружается отчет по прямой идентификации
        /// </summary>
        /// <param name="profile">Профиль</param>
        public void DirectIdentityToWord(List<CognationPresenter> list)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                string text = Fb.Dictionary.LoadReportFromDb(Settings.ToWord(NC.direct));

                double resultMath = list.Last().DirectR;
                double resultMathInvers = list.Last().DirectRR;
                new ReportToWord().Upload(text?
                    .Replace(D_TAB, getTableCognation(list))
                    .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                    .Replace(D_1RES, RtfExcelOut.DoubleToReport(resultMathInvers))
                    .Replace(D_PROFILE_0, list[0]?.ChildProfile.Name));
            }
            catch (Exception err)
            {
                throw new ReportException(err, Common.Res.ExceptionTemplateFound);
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// В Word выгружается таблица генотипов
        /// </summary>
        /// <param name="profiles">Массив профилей для выгрузки</param>
        public void GeneTableToWord(Profile[] profiles)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                GenTableBuild(profiles, out string[] reportRow, out string[] reportColumn, out string[,] reportBody);

                List<List<string>> body = new List<List<string>>();

                for (int i = 0; i < reportRow.Length; i++)
                {
                    List<string> row = new List<string>() { reportRow[i] };
                    for (int j = 0; j < reportBody.GetLength(1); j++)
                        row.Add(reportBody[i, j]);
                    body.Add(row);
                }

                ToRtf toRtf = new ToRtf(new string[] { "" }.Concat(reportColumn).ToList(), body);
                toRtf.SetWidth(new List<int> { 1500 });


                // Выгружаем тело отчета
                string text = Fb.Dictionary.LoadReportFromDb(Settings.ToWord(NC.genetable));
                new ReportToWord().Upload(text.Replace(D_TAB, toRtf.RTF));
            }
            catch (Exception err)
            {
                throw new MegaCException(err, Common.Res.ExceptionTemplateFound);
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// В Word выгружается заключение о степени родства
        /// </summary>
        /// <param name="list"></param>
        /// <param name="method">Метод расчета родства:
        /// 1. Только ребенок
        /// 2. Ребенок и один предполагаемый родитель
        /// 3. Ребенок и два предполагаемых родителя
        /// 4. Ребенок одни известный и один предполагаемый родитель
        /// </param>
        public void RecognationToWord(List<CognationPresenter> list, NC nc)
        {
            if (nc == NC.direct)
            {
                DirectIdentityToWord(list);
                return;
            }

            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                string text = Fb.Dictionary.LoadReportFromDb(Settings.ToWord(nc));

                double resultMath = list.Last().DirectR;
                double result_1Math = list.Last().DirectRR;
                switch (nc)
                {
                    case NC.cognition_s:
                        new ReportToWord().Upload(text?
                            .Replace(D_TAB, getTableCognation(list))
                            .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                            .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                            .Replace(D_PROFILE_1, list[0]?.FirstProfile.Name)
                            .Replace(D_PROFILE_0, list[0]?.ChildProfile.Name));
                        break;
                    case NC.cognition_ss:
                        new ReportToWord().Upload(text?
                            .Replace(D_TAB, getTableCognation(list))
                            .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                            .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                            .Replace(D_PROFILE_1, list[0]?.FirstProfile.Name)
                            .Replace(D_PROFILE_2, list[0]?.SecondProfile.Name)
                            .Replace(D_PROFILE_0, list[0]?.ChildProfile.Name));
                        break;
                    case NC.cognition_ks:
                        new ReportToWord().Upload(text?
                            .Replace(D_TAB, getTableCognation(list))
                            .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                            .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                            .Replace(D_PROFILE_3, list[0]?.FirstProfile.Name)
                            .Replace(D_PROFILE_1, list[0]?.SecondProfile.Name)
                            .Replace(D_PROFILE_0, list[0]?.ChildProfile.Name));
                        break;
                    default:
                        new ReportToWord().Upload(text?
                            .Replace(D_TAB, getTableCognation(list))
                            .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                            .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                            .Replace(D_PROFILE_0, list[0]?.ChildProfile.Name));
                        break;
                }
            }
            catch (Exception err)
            {
                throw new MegaCException(err, Common.Res.ExceptionTemplateFound);
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// Выгрузка отчета по смеси
        /// </summary>
        /// <param name="list"></param>
        public void BlendToWord(List<BlendPresenter> list, NC nc)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                try
                {
                    string text = Fb.Dictionary.LoadReportFromDb(Settings.ToWord(nc));
                    double resultMath = list.Last().DirectR;
                    double result_1Math = list.Last().DirectRR;
                    double resultInvers = list.Last().ReverceR;
                    double reversLR = list.Last().ReverceLR;

                    switch (nc)
                    {
                        case NC.blend_ss:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(D_PROFILE_1, list[0]?.FirstProfile?.Name)
                                .Replace(D_PROFILE_2, list[0]?.SecondProfile?.Name)
                                .Replace(D_PROFILE_0, list[0]?.BlendProfile?.Name)
                                );
                            break;
                        case NC.blend_ks:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(D_PROFILE_3, list[0]?.FirstProfile?.Name)
                                .Replace(D_PROFILE_1, list[0]?.SecondProfile?.Name)
                                .Replace(D_PROFILE_0, list[0]?.BlendProfile?.Name)
                                );
                            break;
                        case NC.blend_su:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
                                .Replace(D_PROFILE_1, list[0]?.FirstProfile?.Name)
                                .Replace(D_PROFILE_0, list[0]?.BlendProfile?.Name)
                                .Replace(D_LR, RtfExcelOut.DoubleToReport(reversLR))
                                );
                            break;
                        case NC.blend_sss:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(D_PROFILE_1, list[0]?.FirstProfile?.Name)
                                .Replace(D_PROFILE_2, list[0]?.SecondProfile?.Name)
                                .Replace(D_PROFILE_4, list[0]?.ThirdProfile?.Name)
                                .Replace(D_PROFILE_0, list[0]?.BlendProfile?.Name)
                                );
                            break;
                        case NC.blend_kss:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                .Replace(D_PROFILE_1, list[0]?.SecondProfile?.Name)
                                .Replace(D_PROFILE_2, list[0]?.ThirdProfile?.Name)
                                .Replace(D_PROFILE_3, list[0]?.FirstProfile?.Name)
                                .Replace(D_PROFILE_0, list[0]?.BlendProfile?.Name)
                                );
                            break;
                        case NC.blend_ksu:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
                                .Replace(D_PROFILE_3, list[0]?.FirstProfile?.Name)
                                .Replace(D_PROFILE_1, list[0]?.SecondProfile?.Name)
                                .Replace(D_PROFILE_0, list[0]?.BlendProfile?.Name)
                                .Replace(D_LR, RtfExcelOut.DoubleToReport(reversLR))
                                );
                            break;
                        case NC.blend_suu:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
                                .Replace(D_PROFILE_1, list[0]?.FirstProfile?.Name)
                                .Replace(D_PROFILE_0, list[0]?.BlendProfile?.Name)
                                .Replace(D_LR, RtfExcelOut.DoubleToReport(reversLR))
                                );
                            break;
                        case NC.blend_ssu:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_INVERS, RtfExcelOut.DoubleToReport(resultInvers))
                                .Replace(D_PROFILE_1, list[0]?.FirstProfile?.Name)
                                .Replace(D_PROFILE_2, list[0]?.SecondProfile?.Name)
                                .Replace(D_PROFILE_0, list[0]?.BlendProfile?.Name)
                                .Replace(D_LR, RtfExcelOut.DoubleToReport(reversLR))
                                );
                            break;
                        default:
                            new ReportToWord().Upload(text
                                .Replace(D_TAB, getTableBlend(list))
                                .Replace(D_RES, RtfExcelOut.DoubleToReport(resultMath))
                                .Replace(D_1RES, RtfExcelOut.DoubleToReport(result_1Math))
                                );
                            break;
                    }
                }
                catch (Exception err)
                {
                    throw new MegaCException(err, Common.Res.ExceptionTemplateFound);
                }
            }
            finally
            {
                Mouse.OverrideCursor = Cursors.Arrow;
            }
        }

        /// <summary>
        /// Отображается отчет сохраненный в базе данных
        /// </summary>
        /// <param name="nc"></param>
        public void ShowWordReport(NC nc)
        {
            SaveWordTemplateToFile(Settings.ToWord(nc));
            _ReportToWord.OpenFromFile(Common.Settings.TEMP_PATH);
        }
        /// <summary>
        /// Отображается отчет сохраненный в базе данных
        /// </summary>
        /// <param name="nc"></param>
        public void ShowWordReportEx(string name)
        {
            SaveWordTemplateToFile(name);
            _ReportToWord.OpenFromFile(Common.Settings.TEMP_PATH);
        }

        #region Получение тела отчета

        private string getTableCognation(List<CognationPresenter> list)
        {
            string header = $@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\qc\lang1049\b\f0 {Common.Res.CognationWindow_Locus}
\cell {Common.Res.LocusWindow_Freq}
\cell {Common.Res.CompareWindow_Formula}
\cell {Common.Res.CompareWindow_Result} \b0
\cell\row
";
            StringBuilder sb = new StringBuilder(header);
            for (int i = 0; i < list.Count - 1; i++)
            {

                sb.Append($@"\trowd\trgaph108\trqc\trrh255\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\fs23\b\ql {list[i].LocusName}\b0\cell 
\pard\intbl\qc {list[i].FreqEqualAlleliesWH}\cell
\pard\intbl\sb100\sa100\qc {list[i].DirectFWH}\cell
\pard\intbl\qc\cf1 {list[i].DirectR:E3}\cell\row
");
            }

            sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
\qc {list.Last().DirectR:E3}\b0\cell\row
");

            return sb.ToString();
        }

        private string getTableBlend(List<BlendPresenter> list)
        {
            if (list.Count() > 0 && list[0].IsLR)
            {
                string header = $@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx5000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
\pard\intbl\qc\lang1049\b\f0\ {Common.Res.CognationWindow_Locus}
\cell\ {Common.Res.LocusWindow_Freq}
\cell\ {Common.Res.CompareWindow_DirectF}
\cell\ {Common.Res.CompareWindow_ReverseF}
\cell {Common.Res.CompareWindow_Result} P (R) 
\cell {Common.Res.CompareWindow_Result} P (R')
\cell\row
";
                StringBuilder sb = new StringBuilder(header);
                for (int i = 0; i < list.Count - 1; i++)
                {
                    sb.Append($@"\trowd\trgaph108\trqc\trrh255\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx2000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx5000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
\pard\intbl\fs23\b\qc {list[i].LocusName}\b0\cell 
\pard\intbl\qc {list[i].FreqEqualAlleliesWH}\cell
\pard\intbl\sb100\sa100\qc {list[i].DirectFWH}\cell
\pard\intbl\sb100\sa100\qc {list[i].ReverseFWH}\cell
\pard\intbl\sb100\sa100\qc {list[i].DirectR:E3}\cell
\pard\intbl\sb100\sa100\qc {list[i].ReverceR:E3}
\cell\row
");
                }

                sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx9000
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx10000
\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
\pard\intbl\qc {list.Last().DirectR:E3}\cell
\qc {list.Last().ReverceR:E3}\b0\cell\row
");
                return sb.ToString();
            }
            else
            {
                string header = $@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\qc\lang1049\b\f0\ {Common.Res.CognationWindow_Locus}
\cell\ {Common.Res.LocusWindow_Freq}
\cell\ {Common.Res.CompareWindow_Formula}
\cell\ {Common.Res.CompareWindow_Result}
\cell\row
";
                StringBuilder sb = new StringBuilder(header);

                for (int i = 0; i < list.Count - 1; i++)
                {
                    _ = sb.Append($@"\trowd\trgaph108\trqc\trrh255\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx1487
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx3046
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\fs23\b\qc {list[i].LocusName}\b0\cell 
\pard\intbl\qc {list[i].FreqEqualAlleliesWH}\cell
\pard\intbl\sb100\sa100\qc {list[i].DirectFWH}\cell
\pard\intbl\qc\cf1 {list[i].DirectR:E3}\cell\row
");
                }

                sb.Append($@"\trowd\trgaph108\trqc\trrh422\trbrdrl\brdrs\brdrw10 \trbrdrt\brdrs\brdrw10 \trbrdrr\brdrs\brdrw10 \trbrdrb\brdrs\brdrw10 \trpaddl108\trpaddr108\trpaddfl3\trpaddfr3
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx6873
\clvertalc\clbrdrl\brdrw10\brdrs\clbrdrt\brdrw10\brdrs\clbrdrr\brdrw10\brdrs\clbrdrb\brdrw10\brdrs\cellx8358
\pard\intbl\ql\lang1049\fs23\b\f0 {Common.Res.CompareWindow_Total}\cell
\qc {list.Last().DirectR:E3}\b0\cell\row
");

                return sb.ToString();
            }
        }

        #endregion

        #endregion

        #region Helper

        /// <summary>
        /// Класс выгрузки отчета в Excel
        /// </summary>
        private readonly ReportToExcel _ReportToExcel = new ReportToExcel();

        /// <summary>
        /// Класс выгрузки отчета в Word
        /// </summary>
        private readonly ReportToWord _ReportToWord = new ReportToWord();

        /// <summary>
        /// Получает шаблон отчета Excel из базы данных и сохраняет его во временный файл,
        /// если шаблон отчета не найден выгружается файл по умолчанию
        /// </summary>
        /// <param name="typeTemplates">Тип отчета</param>
        public static void SaveExcelTemplateToFile(string templateName)
        {
            string text = Fb.Dictionary.LoadReportFromDb(templateName, "empty_excel");
            File.WriteAllBytes(Common.Settings.TEMP_PATH, Convert.FromBase64String(text));
        }

        /// <summary>
        /// Получает шаблон отчета Word из базы данных и сохраняет его во временный файл
        /// </summary>
        /// <param name="typeTemplates">Тип отчета</param>
        private void SaveWordTemplateToFile(string templateName)
        {
            string text = Fb.Dictionary.LoadReportFromDb(templateName);
            if (!String.IsNullOrEmpty(text))
                Common.Routing.SaveToFile(Common.Settings.TEMP_PATH, text);
            else
                Common.Routing.SaveToFile(Common.Settings.TEMP_PATH, String.Empty);
        }

        /// <summary>
        /// Строится таблица смесей
        /// </summary>
        /// <param name="profiles">Профили для построения таблицы</param>
        /// <param name="reportColumn">Столбцы таблицы</param>
        /// <param name="reportRow">Строки таблицы</param>
        /// <param name="reportBody">Тело отчета</param>
        private void GenTableBuild(Profile[] profiles, out string[] reportColumn, out string[] reportRow, out string[,] reportBody)
        {
            reportColumn = profiles.SelectMany(n => n.Locuses).LocusOrderEx().Select(n => n.Name).Distinct().ToArray();
            reportRow = profiles.Select(n => n.Name).ToArray();
            reportBody = new string[reportColumn.Length, reportRow.Length];
            int i = 0;
            foreach (Profile p in profiles)
            {
                // Проверяем, является ли профиль смешанным или чистым
                bool isClearProfile = p.Locuses.Where(n => n.Allelies.Count() > 2).Count() == 0;
                int j = 0;

                foreach (string rr in reportColumn)
                {
                    try
                    {
                        IEnumerable<Locus> locus = profiles[i].Locuses.Where(n => n.Name == rr);
                        if (locus.Count() == 0)
                            continue;

                        IEnumerable<string> allele = locus.First().Allelies.OrderBy(n => n.Ord).Select(n => n.Name);
                        if (allele.Count() == 0)
                            continue;

                        if (isClearProfile && allele.Count() == 1)
                            reportBody[j, i] = $"{allele.FirstOrDefault()}; {allele.FirstOrDefault()}";
                        else
                            reportBody[j, i] = allele.Aggregate(String.Empty, (n, next) => n == String.Empty ? next : n + "; " + next);
                    }
                    finally
                    {
                        j++;
                    }
                }
                i++;
            }
        }

        #endregion

    }
}
