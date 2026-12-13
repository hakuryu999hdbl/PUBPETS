using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Blackjack_Game
{
    public sealed class TextLogPanel : MonoBehaviour
    {
        [System.Serializable]
        private class Row
        {
            public GameObject root;
            public Text speaker;
            public Text body;
            public Button replay;
        }

        [SerializeField] private GameObject panel;
        [SerializeField] private Button avg, cg, close, older, newer;
        [SerializeField] private Text range;
        [SerializeField] private Row[] rows;
        [SerializeField] private AudioSource playback;
        [SerializeField] private AudioSource buttonSounds;
        private bool previousIgnorePause;

        private const int Capacity = 200;
        private readonly List<(string speaker, string body, AudioClip voice)> entries = new(Capacity);
        private int first;
        private float previousScale;
        private bool previousPause;
        public bool IsOpen { get; private set; }

        private void Awake()
        {
            avg.onClick.AddListener(Open);
            cg.onClick.AddListener(Open);
            close.onClick.AddListener(Close);
            older.onClick.AddListener(() => Scroll(-rows.Length));
            newer.onClick.AddListener(() => Scroll(rows.Length));
            playback.ignoreListenerPause = true;
            for (int i = 0; i < rows.Length; i++)
            {
                int slot = i;
                rows[i].replay.onClick.AddListener(() => Replay(slot));
            }
        }

        // CG cues do not activate the AVG nameplate. Read the localized label
        // directly, even if the corresponding GameObject has never been enabled.
        private static string Speaker(List<GameObject> names, string cue)
        {
            int index = cue switch
            {
                "me" => 0, "anto" => 1, "hetty" => 2, "alice" => 3,
                "npc_1" => 5, "npc_2" => 6, "enemy" => 8, "eirik" => 10, "doll3" => 12,
                "CG" or "thor" or "godfather" or "husband" => -1,
                _ when cue.Contains("_CG_") || cue.Contains("---NEXT---") => -1,
                _ => names.FindIndex(item => item && item.activeSelf)
            };
            if (index < 0 || index >= names.Count || !names[index]) return "";
            if (names[index].TryGetComponent<language>(out var localized))
                return localized.GetLocalizedText();
            return names[index].TryGetComponent<Text>(out var label) ? label.text : "";
        }

        public void Record(string body, List<GameObject> names, string cue, AudioClip voice)
        {
            if (string.IsNullOrWhiteSpace(body)) return;
            string speaker = Speaker(names, cue);
            if (entries.Count == Capacity) entries.RemoveAt(0);
            entries.Add((speaker, body.TrimEnd(), voice));
        }

        private void Open()
        {
            if (IsOpen || entries.Count == 0 || Time.timeScale <= 0f) return;
            previousScale = Time.timeScale;
            previousPause = AudioListener.pause;
            // Anim_Trigger plays both hover and press sounds through AudioManager_2.
            if (buttonSounds)
            {
                previousIgnorePause = buttonSounds.ignoreListenerPause;
                buttonSounds.ignoreListenerPause = true;
            }
            IsOpen = true;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            panel.SetActive(true);
            first = 0;
            Scroll(entries.Count);
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            playback.Stop();
            playback.clip = null;
            AudioListener.pause = previousPause;
            if (buttonSounds) buttonSounds.ignoreListenerPause = previousIgnorePause;
            Time.timeScale = previousScale;
            panel.SetActive(false);
        }

        private void OnDisable() => Close();

        private void Update()
        {
            float wheel = Input.mouseScrollDelta.y;
            if (!IsOpen)
            {
                if (wheel > 0 && (avg.isActiveAndEnabled || cg.isActiveAndEnabled)) Open();
                return;
            }
            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)) Close();
            else if (wheel != 0) Scroll(wheel > 0 ? -1 : 1);
        }

        private void Replay(int slot)
        {
            playback.Stop();
            playback.clip = entries[first + slot].voice;
            playback.Play();
        }

        private void Scroll(int delta)
        {
            first = Mathf.Clamp(first + delta, 0, Mathf.Max(0, entries.Count - rows.Length));
            int end = Mathf.Min(entries.Count, first + rows.Length);
            older.interactable = first > 0;
            newer.interactable = end < entries.Count;
            // The shared button controller animates scale only.
            older.targetGraphic.color = older.interactable ? Color.white : older.colors.disabledColor;
            newer.targetGraphic.color = newer.interactable ? Color.white : newer.colors.disabledColor;
            range.text = $"{first + 1} – {end}   /   {entries.Count}";
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                row.root.SetActive(first + i < end);
                if (!row.root.activeSelf) continue;
                var entry = entries[first + i];
                row.body.text = entry.body;
                row.speaker.text = entry.speaker;
                row.speaker.transform.parent.gameObject.SetActive(entry.speaker.Length > 0);
                row.replay.gameObject.SetActive(entry.voice != null);
            }
        }
    }
}
