using LIteGL.Core;
using System;
using hco = LIteGL.Core.Observer;

namespace LiteGL.Handlers
{
    public class SCHandler : BaseHandler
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
            Start(new MessageInfo { MessageType = MessageType.ActivateAdmin, obj = flag });
            Common.SysMessage.Start(new hco.SysMessageInfo { MessageType = hco.MessageType.ActivateAdmin, obj = flag });
        }

        public void ActivateModerator(bool flag)
        {
#if TRIAL
            Start(new MessageInfo { MessageType = MessageType.ActivateModerator, obj = true });
            Common.SysMessage.Start(new hco.SysMessageInfo { MessageType = hco.MessageType.ActivateModerator,  obj = true });
#else
            Start(new MessageInfo { MessageType = MessageType.ActivateModerator, obj = flag });
            Common.SysMessage.Start(new hco.SysMessageInfo { MessageType = hco.MessageType.ActivateModerator,  obj = flag });
#endif
        }
        /// <summary>
        /// Устанавливается новый пароль администратора в базе
        /// </summary>
        /// <param name="pswd"></param>
        public void SetAdminPswd(string pswd)
        {
            base.Start(new MessageInfo { MessageType = MessageType.SetAdminPswd, obj = pswd });
        }

        /// <summary>
        /// Устанавливается новый пароль для модератора
        /// </summary>
        /// <param name="pswd"></param>
        public void SetModeratorPswd(string pswd)
        {
            base.Start(new MessageInfo { MessageType = MessageType.SetModeratorPswd, obj = pswd });
        }

        /// <summary>
        /// Устанавливается новый пароль для пользователя системы
        /// </summary>
        /// <param name="pswd">Пароль пользователя системы</param>
        public void SetUserPswd(string pswd)
        {
            base.Start(new MessageInfo { MessageType = MessageType.SetUserPswd, obj = pswd });
        }

        /// <summary>
        /// Сбрасывается пользовательский и админский пароли
        /// </summary>
        public void ClearAdminUserPswd()
        {
            base.Start(new MessageInfo { MessageType = MessageType.SetUserPswd });
        }

        /// <summary>
        /// Загружена другая база дан
        /// </summary>
        public void LoadedOtherDb()
        {
            base.Start(new MessageInfo { MessageType = MessageType.LoadedDataFromOtherDb });
        }
    }
}
