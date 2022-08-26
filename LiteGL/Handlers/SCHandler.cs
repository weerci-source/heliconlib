using LIteGL.Core;
using LIteGL.Core.Observer;
using System;

namespace LiteGL.Handlers
{
    public class SCHandler
    {
        #region Constructors

        private static readonly object syncRoot = new Object();
        private static SCHandler _SCHandler;
        public static SCHandler Item
        {
            get
            {
                lock (syncRoot)
                {
                    if (_SCHandler == null)
                        _SCHandler = new SCHandler();
                }
                return _SCHandler;
            }
        }
        private SCHandler() : base() { }

        #endregion

        /// <summary>
        /// Активируется профиль администратора
        /// </summary>
        /// <param name="flag">Если активируется профиль администратора - true, если профиль администратора деактивируется - false</param>
        public void ActivateAdmin(bool flag)
        {
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.ActivateAdmin, obj = flag });
            Common.SysMessage.Start(new SysMessageInfo { MessageType = MessageType.ActivateAdmin, obj = flag });
        }

        public void ActivateModerator(bool flag)
        {
#if TRIAL
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.ActivateModerator, obj = true });
            Common.SysMessage.Start(new SysMessageInfo { MessageType = MessageType.ActivateModerator,  obj = true });
#else
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.ActivateModerator, obj = flag });
            Common.SysMessage.Start(new SysMessageInfo { MessageType = MessageType.ActivateModerator,  obj = flag });
#endif
        }
        /// <summary>
        /// Устанавливается новый пароль администратора в базе
        /// </summary>
        /// <param name="pswd"></param>
        public void SetAdminPswd(string pswd)
        {
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.SetAdminPswd, obj = pswd });
        }

        /// <summary>
        /// Устанавливается новый пароль для модератора
        /// </summary>
        /// <param name="pswd"></param>
        public void SetModeratorPswd(string pswd)
        {
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.SetModeratorPswd, obj = pswd });
        }

        /// <summary>
        /// Устанавливается новый пароль для пользователя системы
        /// </summary>
        /// <param name="pswd">Пароль пользователя системы</param>
        public void SetUserPswd(string pswd)
        {
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.SetUserPswd, obj = pswd });
        }

        /// <summary>
        /// Сбрасывается пользовательский и админский пароли
        /// </summary>
        public void ClearAdminUserPswd()
        {
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.SetUserPswd });
        }

        /// <summary>
        /// Загружена другая база дан
        /// </summary>
        public void LoadedOtherDb()
        {
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.LoadedDataFromOtherDb });
        }
    }
}
