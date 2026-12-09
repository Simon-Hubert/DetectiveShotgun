using TMPro;
using UnityEngine;

namespace DShotgun
{
    public class QuestEntry : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _title;

        public void Init(JournalEntryData data)
        {
            _title.text = data.Text;
        }

        public void Complete()
        {
            _title.fontStyle |= FontStyles.Strikethrough;
        }
    }
}
