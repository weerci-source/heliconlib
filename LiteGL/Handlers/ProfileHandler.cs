using LiteGL.Data;
using LiteGL.Model;
using LIteGL.Core.Observer;
using System;
using System.Collections.Generic;

namespace LiteGL.Handlers
{
    public class ProfileHandler
    {
        #region Constructor

        private static readonly object syncRoot = new Object();
        private static ProfileHandler _ProfileHandler;
        public static ProfileHandler Item
        {
            get
            {
                lock (syncRoot)
                {
                    if (_ProfileHandler == null)
                        _ProfileHandler = new ProfileHandler();
                }
                return _ProfileHandler;
            }
        }

        #endregion

        /// <summary>
        /// Из файла загружается список профилей
        /// </summary>
        /// <param name="profiles"></param>
        public void AddProfileFromFile(IEnumerable<Profile> profiles)
        {
            if (profiles == null)
                return;

            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.AddProfileFromFile, obj = profiles });
        }

        /// <summary>
        /// Из файла загружается список экспертов
        /// </summary>
        /// <param name="profiles"></param>
        public void ImprotExpertFromFile(IEnumerable<Profile> profiles)
        {
            if (profiles == null)
                return;

            Fb.Profile.Import(profiles);

            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.ImportExpertFromFile, obj = profiles });
        }


        /// <summary>
        /// Редактируется профиль, загруженный из файла
        /// </summary>
        /// <param name="profiles"></param>
        public void EditProfileFromFile(Profile profile)
        {
            if (profile == null)
                return;

            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.EditProfileFromFile, obj = profile });
        }

        /// <summary>
        /// Добавляется новый профиль в список профилей
        /// </summary>
        /// <param name="profile">Добавляемый профиль</param>
        public void Add(Profile profile)
        {
            if (profile == null)
                return;

            Fb.Profile.Add(profile);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.AddProfile, obj = profile });
        }

        /// <summary>
        /// Редактируется существующий профиль
        /// </summary>
        /// <param name="profile">Редактируемый профиль</param>
        public void Edit(Profile profile)
        {
            if (profile == null)
                return;

            Fb.Profile.Edit(profile);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.EditProfile, obj = profile });
        }

        /// <summary>
        /// Удаление профиля
        /// </summary>
        /// <param name="profile">Удаляемый профиль</param>
        public void Delete(IList<Profile> profile)
        {
            if (profile == null)
                return;

            Fb.Profile.Delete(profile);
            foreach (var item in profile)
                SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.DeleteProfile, obj = item });
        }

        /// <summary>
        /// Локус добавляется в существующий профиль
        /// </summary>
        /// <param name="profile">Профиль</param>
        /// <param name="locus">Локус</param>
        public void AddLocus(Profile profile, Locus locus)
        {
            if (profile == null || locus == null)
                return;

            Fb.Profile.AddLocus(profile, locus);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.AddProfileLocus, obj = profile, obj1 = locus });
        }

        /// <summary>
        /// Локус удаляется из профиля
        /// </summary>
        /// <param name="profile">Профиль</param>
        /// <param name="locus">Локус</param>
        public void DeleteLocus(Profile profile, Locus locus)
        {
            if (profile == null || locus == null)
                return;

            Fb.Profile.DeleteLocus(profile, locus);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.DeleteProfileLocus, obj = profile, obj1 = locus });
        }

        /// <summary>
        /// В профиль добавляется аллель
        /// </summary>
        /// <param name="profile">Профиль</param>
        /// <param name="allele">Аллель</param>
        public void AddAllele(Profile profile, Allele allele)
        {
            if (profile == null || allele == null)
                return;

            Fb.Profile.AddAllele(profile, allele);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.AddAlleleToProfile, obj = profile, obj1 = allele });
        }

        /// <summary>
        /// Из профиля удаляется аллель
        /// </summary>
        /// <param name="profile">Профиль</param>
        /// <param name="allele">Аллель</param>
        public void DeleteAllele(Profile profile, Allele allele)
        {
            if (profile == null || allele == null)
                return;

            Fb.Profile.DeleteAllele(profile, allele);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.DeleteAlleleFromProfile, obj = profile, obj1 = allele });
        }
        /// <summary>
        /// Изменяются условия отображения профилей
        /// </summary>
        public void ChangeVisibleProfilies()
        {
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.ChangeVisibleProfilies });
        }

    }
}
