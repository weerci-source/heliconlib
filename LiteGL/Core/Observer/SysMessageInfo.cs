using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HLibCore.Observer
{
    /// <summary>
    /// The information is contained in the message
    /// </summary>
    public class SysMessageInfo
    {
        public MessageType MessageType { get; set; }
        public object obj { get; set; }
        public object obj1 { get; set; }

    }

    /// <summary>
    /// Type of message
    /// </summary>
    public enum MessageType
    {
        None,
        /// <summary>
        /// Создается новый локус
        /// </summary>
        AddLocus,
        /// <summary>
        /// Редактируется существующий локус
        /// </summary>
        EditLocus,
        /// <summary>
        /// Удаляется существующий локус
        /// </summary>
        DeleteLocus,
        /// <summary>
        /// Изменяется порядок локуса в упорядоченной по полю Ord последовательности
        /// </summary>
        OrderLocus,
        /// <summary>
        /// Создается новая аллель
        /// </summary>
        AddAllele,
        /// <summary>
        /// Редактируется существующая аллель
        /// </summary>
        EditAllele,
        /// <summary>
        /// Удаляется существующая аллель
        /// </summary>
        DeleteAllele,
        /// <summary>
        /// Added the population
        /// </summary>
        AddPopulation,
        /// <summary>
        /// Edit exist population
        /// </summary>
        EditPopulation,
        /// <summary>
        /// Delete exist population
        /// </summary>
        DeletePopulation,
        /// <summary>
        /// Удаляются все временные аллели
        /// </summary>
        DeleteAllTempAllele,
        /// <summary>
        /// Adding new synonym
        /// </summary>
        AddSynonym,
        /// <summary>
        /// Edit name of symonyms
        /// </summary>
        EditSynonym,
        /// <summary>
        /// Удаляется существующий синоним
        /// </summary>
        DeleteSynonym,
        /// <summary>
        /// Добавляются профили, загруженные из файла
        /// </summary>
        AddProfileFromFile,
        /// <summary>
        /// Редактируется профиль созданный из файла
        /// </summary>
        EditProfileFromFile,
        /// <summary>
        /// Создается новый профиль
        /// </summary>
        AddProfile,
        /// <summary>
        /// Редактируется существующий профиль
        /// </summary>
        EditProfile,
        /// <summary>
        /// Удаляется существующий профиль
        /// </summary>
        DeleteProfile,
        /// <summary>
        /// В существующий профиль добавляется локус
        /// </summary>
        AddProfileLocus,
        /// <summary>
        /// Из профиля удаляется локус
        /// </summary>
        DeleteProfileLocus,
        /// <summary>
        /// В профиль добавляется аллель
        /// </summary>
        AddAlleleToProfile,
        /// <summary>
        /// Из профиля удаляется аллель
        /// </summary>
        DeleteAlleleFromProfile,
        /// <summary>
        /// Изменились условия отображения профилей
        /// </summary>
        ChangeVisibleProfilies,
        /// <summary>
        /// Активируется профиль администратора
        /// </summary>
        ActivateAdmin,
        /// <summary>
        /// Активируется профль модератора
        /// </summary>
        ActivateModerator,
        /// <summary>
        /// Устанавливаетя пароль для администратора системы
        /// </summary>
        SetAdminPswd,
        /// <summary>
        /// Устанавливается пароль для модератора системы
        /// </summary>
        SetModeratorPswd,
        /// <summary>
        /// Устанавливается пароль для пользователя системы
        /// </summary>
        SetUserPswd,
        /// <summary>
        /// Извещение о том, что были залиты данные из другой базы
        /// </summary>
        LoadedDataFromOtherDb,
        /// <summary>
        /// Извещение о том что в базу были добавлены профили экспертов
        /// </summary>
        ImportExpertFromFile,
        /// <summary>
        /// Извещение об изменении свойств программы
        /// </summary>
        EditSetting,
        /// <summary>
        /// ИЗвещение о том, что мутация для локуса установленна в значение = 1
        /// </summary>
        ClearMutation,
    }
}
