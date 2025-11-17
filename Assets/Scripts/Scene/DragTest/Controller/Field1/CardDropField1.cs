using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Scene.DragTest.DragDrop
{
    /// <summary>
    /// カード用のドロップフィールド
    /// DeckDataの管理とカード固有のロジックを担当
    /// </summary>
    public class CardDropField1 : DropFieldBase
    {
        private DeckData _deckData = new();
        private IDropFieldView _view;

        public DeckData GetDeckData() => _deckData;

        protected override void OnAwake()
        {
            _view = _viewObject.GetComponent<IDropFieldView>();
        }

        /// <summary>
        /// 初期化（カードデータをセットして表示を更新）
        /// </summary>
        public async UniTask Init(IEnumerable<CardData> datas)
        {
            _deckData = new DeckData(datas);
            await Refresh();
        }

        /// <summary>
        /// 表示を更新（全削除して再生成）
        /// </summary>
        public async UniTask Refresh()
        {
            ClearAllFieldObjects();
            await SpawnFieldObjectsAsync();
        }

        /// <summary>
        /// DeckDataに基づいてすべてのFieldObjectを生成
        /// </summary>
        private async UniTask SpawnFieldObjectsAsync()
        {
            var taskList = _deckData.Cards.Select(data => CreateFieldObject(data));
            await UniTask.WhenAll(taskList);
        }

        /// <summary>
        /// ホバー開始時の処理
        /// </summary>
        public override void OnHoverEnter(FieldObject fieldObject)
        {
            base.OnHoverEnter(fieldObject);
            _view?.OnHoverEnter(fieldObject.Data);
        }

        /// <summary>
        /// ホバー終了時の処理
        /// </summary>
        public override void OnHoverExit(FieldObject fieldObject)
        {
            base.OnHoverExit(fieldObject);
            _view?.OnHoverExit(fieldObject.Data);
        }

        /// <summary>
        /// カードがドロップされた時の処理
        /// </summary>
        public override void OnDrop(FieldObject fieldObject)
        {
            fieldObject.SetDragEvent(OnBeginDrag, OnDrag, OnEndDrag);

            if (fieldObject.Data is CardData cardData)
            {
                // 1毎追加
                _deckData.AddCard(new CardData(cardData.Id, cardData.Color, 1));
            }

            _view?.OnDrop(fieldObject.Data);
            Refresh().Forget();
        }

        /// <summary>
        /// カードが削除される時の処理
        /// </summary>
        public override void OnRemove(FieldObject fieldObject)
        {
            GameObject.Destroy(fieldObject.gameObject);

            if (fieldObject.Data is CardData cardData)
            {
                // 1毎抜く
                _deckData.RemoveCard(new CardData(cardData.Id, cardData.Color, 1));
            }

            _view?.OnRemove(fieldObject.Data);
            Refresh().Forget();
        }
    }
}
