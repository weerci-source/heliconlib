using LiteGL.CommonSet;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace LiteGL.Research
{
    /// <summary>
    /// Класс содержит результаты расчета смеси по определенному методу в виде списка BlendPresenter
    /// который дополняется записями содержащими итоговую по списку информацию
    /// </summary>
    public static class GridBlend
    {
        /// <summary>
        /// Результаты расчета смесей
        /// </summary>
        static readonly List<BlendPresenter> _Presenter = BlendPresenter.Presenter;

        /// <summary>
        /// Строки содержащие расчеты для профиля с добавлением итоговых значений
        /// </summary>
        public static List<BlendPresenter> Items = new List<BlendPresenter>();

        public static void Refresh(ICollectionView gridView)
        {
            if (_Presenter.Count == 0)
            {
                Items.Clear();
                return;
            }

            Items.Clear();
            Items.AddRange(_Presenter);
            if (Items[0].IsLR)
                Items.Add(new BlendPresenter
                {
                    LocusName = Common.Res.CompareWindow_ResultLR_1,
                    ReverceLR = Items.Where(n => n.PresenterType == PresenterType.TOTAL).FirstOrDefault().ReverceLR,
                    PresenterType = PresenterType.REVERSE
                });
            else
                Items.Add(new BlendPresenter
                {
                    LocusName = Common.Res.CompareWindow_Inverse,
                    DirectRR = Items.Where(n => n.PresenterType == PresenterType.TOTAL).FirstOrDefault().DirectRR,
                    PresenterType = PresenterType.REVERSE
                });
            gridView.Refresh();
        }

        public static void Clear()
        {
            Items.Clear();
        }
    }

    public static class GridCognition
    {
        /// <summary>
        /// Результаты расчета смесей
        /// </summary>
        static readonly List<CognationPresenter> _Presenter = CognationPresenter.Presenter;

        /// <summary>
        /// Строки содержащие расчеты для профиля с добавлением итоговых значений
        /// </summary>
        public static List<CognationPresenter> Items = new List<CognationPresenter>();

        public static void Refresh(ICollectionView gridView)
        {
            if (_Presenter.Count == 0)
            {
                Items.Clear();
                return;
            }

            Items.Clear();
            Items.AddRange(_Presenter);
            Items.Add(new CognationPresenter
            {
                LocusName = Common.Res.CompareWindow_Inverse,
                DirectR = Items.Where(n => n.IsLast == true).FirstOrDefault().DirectRR,
                IsLast = true
            });

            gridView.Refresh();

        }
    }
}


