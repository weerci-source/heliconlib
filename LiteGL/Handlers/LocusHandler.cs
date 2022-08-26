using LiteGL.Data;
using LiteGL.Model;
using LIteGL.Core.Observer;
using System;
using System.Collections.Generic;

namespace LiteGL.Handlers
{
    public class LocusHandler
    {
        #region Constructor

        private static readonly object syncRoot = new Object();
        private static LocusHandler _LocusHandler;
        public static LocusHandler Item
        {
            get
            {
                lock (syncRoot)
                {
                    if (_LocusHandler == null)
                        _LocusHandler = new LocusHandler();
                }
                return _LocusHandler;
            }
        }
        private LocusHandler() : base() { }

        #endregion

        #region Methods

        /// <summary>
        /// Добавляется новый локус в список локусов
        /// </summary>
        /// <param name="locus">Локус, который добавляется в базу данных и в локальный кеш</param>
        /// <returns>Идентификатор добавленного локуса из базы</returns>
        public void Add(Locus locus)
        {
            if (locus == null)
                return;

            Fb.Locus.Add(locus);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.AddLocus, obj = locus });
        }

        /// <summary>
        /// Редактирование локуса
        /// </summary>
        /// <param name="locus">Редактируемый локус</param>
        public void Edit(Locus locus)
        {
            if (locus == null)
                return;

            Fb.Locus.Edit(locus);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.EditLocus, obj = locus });
        }

        /// <summary>
        /// Удаление локуса из базы и внутреннего кэша
        /// </summary>
        /// <param name="locus">Локус, предназначенный для удаления</param>
        public void Delete(IList<Locus> locus)
        {
            if (locus == null)
                return;

            Fb.Locus.Delete(locus);
            foreach (var item in locus)
                SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.DeleteLocus, obj = item });
        }

        /// <summary>
        /// Локусу добавляется новая аллель
        /// </summary>
        /// <param name="locusId">Идентификатор локуса, к которому добавляется аллель</param>
        /// <param name="allele">Аллель, добавляемая к локусу</param>
        public void AddAllele(Allele allele)
        {
            if (allele == null)
                return;

            Fb.Locus.AddAllele(allele);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.AddAllele, obj = allele });
        }

        public void AddTempAllele(Allele allele)
        {
            if (allele == null)
                return;

            Fb.Locus.AddTempAllele(allele);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.AddAllele, obj = allele });
        }
        /// <summary>
        /// Алель удаляется из локуса
        /// </summary>
        /// <param name="allele">Аллель, удаляемая из локуса</param>
        public void DeleteAllele(IList<Allele> alleles)
        {
            if (alleles == null || alleles.Count == 0)
                return;

            Fb.Locus.DeleteAllele(alleles);
            foreach (var item in alleles)
                SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.DeleteAllele, obj = item });
        }

        public void DeleteTempAllele(IList<Allele> alleles)
        {
            if (alleles == null || alleles.Count == 0)
                return;

            Fb.Locus.DeleteTempAllele(alleles);
            foreach (var item in alleles)
                SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.DeleteAllele, obj = item });
        }

        public void DeleteAllTempAllele()
        {

            Fb.Locus.DeleteAllTempAllele();
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.DeleteAllTempAllele });
        }

        /// <summary>
        /// Add synonym to synonym's list
        /// </summary>
        /// <param name="synonyms">Adding synonym</param>
        /// <returns>Added synonym</returns>
        public Synonym AddSynonym(Locus locus, string name)
        {
            if (locus == null)
                return null;

            Synonym item = Fb.Locus.AddSyn(locus, name);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.AddSynonym, obj = item });
            
            return item;
        }

        /// <summary>
        /// Edit name of the symonym
        /// </summary>
        /// <param name="synonym">The synonym with changed name</param>
        public void EditSynonym(Synonym synonym)
        {
            if (synonym is null)
                return;

            Fb.Locus.EditSyn(synonym);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.EditSynonym, obj = synonym });
        }

        /// <summary>
        /// Синоним удаляется из списка синонимов
        /// </summary>
        /// <param name="synonyms">Список удаляемых синонимов</param>
        public void DeleteSynonym(IList<Synonym> synonyms)
        {
            if (synonyms == null || synonyms.Count == 0)
                return;

            Fb.Locus.DeleteSyn(synonyms);
            foreach (var item in synonyms)
                SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.DeleteSynonym, obj = item });
        }


        /// <summary>
        /// Редактирование выбранной аллели
        /// </summary>
        /// <param name="allele">Выбранная аллель</param>
        public void EditAllele(Allele allele)
        {
            if (allele == null)
                return;

            Fb.Locus.EditAllele(allele);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.EditAllele, obj = allele });
        }

        public void EditTempAllele(CheckedAllele allele)
        {
            if (allele == null)
                return;

            Fb.Locus.EditTempAllele(allele);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.EditAllele, obj = allele });
        }

        /// <summary>
        /// Изменение места локуса в списке локусов
        /// </summary>
        /// <param name="fromLocus">Локус, который перемещается</param>
        /// <param name="toLocus">Локус, на место которого перемещается локус</param>
        public void Move(Locus fromLocus, Locus toLocus)
        {
            if (fromLocus == null || toLocus == null)
                return;

            Fb.Locus.Move(fromLocus, toLocus);
            SysMessage.Get.Start(new SysMessageInfo { MessageType = MessageType.OrderLocus, obj = fromLocus, obj1 = toLocus });
        }

        #endregion

    }
}
