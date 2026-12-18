using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CabbageOnTheLine
{
    public sealed class GameUi : MonoBehaviour
    {
        [Serializable]
        private struct StoryLine
        {
            public Sprite portrait;
            public LocalizedString speaker;
            public LocalizedString text;
        }

        [SerializeField] private Round round;
        [SerializeField] private CanvasGroup menu;
        [SerializeField] private CanvasGroup story;
        [SerializeField] private CanvasGroup hud;
        [SerializeField] private CanvasGroup result;
        [SerializeField, Min(0.01f)] private float fadeSeconds = 0.22f;

        [Header("Menu")]
        [SerializeField] private Text recordLabel;
        [SerializeField] private Button playButton;
        [SerializeField] private Button russianButton;
        [SerializeField] private Button englishButton;

        [Header("Dialogue")]
        [SerializeField] private Image storyPortrait;
        [SerializeField] private Text storySpeaker;
        [SerializeField] private Text storyText;
        [SerializeField] private Text nextLabel;
        [SerializeField] private StoryLine[] intro;
        [SerializeField] private StoryLine[] victory;
        [SerializeField] private StoryLine[] defeat;

        [Header("Result")]
        [SerializeField] private Text resultTitle;
        [SerializeField] private Text resultRecord;
        [SerializeField] private Text replayLabel;

        private static bool replay;
        private StringTable table;
        private CanvasGroup visible;
        private CanvasGroup afterStory;
        private StoryLine[] lines;
        private int lineIndex;

        private IEnumerator Start()
        {
            visible = menu;
            round.Finished += ShowEnding;
            yield return LoadText();

            if (replay && playButton.interactable)
                SwitchTo(hud);

            replay = false;
        }

        private void OnApplicationQuit() => replay = false;

        private void OnDestroy()
        {
            if (round)
                round.Finished -= ShowEnding;
        }

        public string Localize(string key, params object[] args)
        {
            var entry = table ? table.GetEntry(key) : null;
            return entry == null ? key : entry.GetLocalizedString(args);
        }

        public void SelectLanguage(string code)
        {
            if (!CanUse(menu))
                return;

            var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
            if (!locale)
                return;

            LocalizationSettings.SelectedLocale = locale;
            StartCoroutine(LoadText());
        }

        private IEnumerator LoadText()
        {
            menu.interactable = false;
            yield return LocalizationSettings.InitializationOperation;

            var load = LocalizationSettings.StringDatabase.GetTableAsync("Game Text");
            yield return load;
            table = load.IsValid() ? load.Result : null;

            string code = table ? table.LocaleIdentifier.Code : null;
            russianButton.interactable = code != "ru";
            englishButton.interactable = code != "en";
            playButton.interactable = table && round.Ready;
            menu.interactable = true;

            if (!table)
                recordLabel.text = "Не удалось загрузить переводы.";
            else
                recordLabel.text = round.Ready ? GetRecordText() : Localize("scene_error");
        }

        public void Play()
        {
            if (CanUse(menu) && playButton.interactable)
                ShowStory(intro, hud);
        }

        public void Quit()
        {
            if (!CanUse(menu))
                return;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void ShowStory(StoryLine[] slides, CanvasGroup next)
        {
            if (slides == null || slides.Length == 0)
            {
                SwitchTo(next);
                return;
            }

            afterStory = next;
            lines = slides;
            lineIndex = 0;
            DisplayLine();
            SwitchTo(story);
        }

        private void DisplayLine()
        {
            var slide = lines[lineIndex];
            storySpeaker.text = slide.speaker.GetLocalizedString();
            storyText.text = slide.text.GetLocalizedString();
            storyPortrait.sprite = slide.portrait;
            string lastButton = afterStory == hud ? "go" : "result";
            nextLabel.text = Localize(lineIndex < lines.Length - 1 ? "next" : lastButton);
        }

        public void NextLine()
        {
            if (!CanUse(story))
                return;

            lineIndex++;
            if (lineIndex < lines.Length)
                DisplayLine();
            else
                SwitchTo(afterStory);
        }

        private void ShowEnding(bool won)
        {
            resultTitle.text = Localize(won ? "won" : "lost");
            resultRecord.text = Localize("time", round.Elapsed) + "     " + GetRecordText();
            replayLabel.text = Localize("replay");
            ShowStory(won ? victory : defeat, result);
        }

        public void Replay()
        {
            int scene = SceneManager.GetActiveScene().buildIndex;
            if (!CanUse(result) || scene < 0)
                return;

            result.interactable = false;
            replay = true;
            SceneManager.LoadSceneAsync(scene);
        }

        private string GetRecordText() => round.RecordMs > 0
            ? Localize("record", round.RecordMs / 1000f)
            : Localize("no_record");

        private bool CanUse(CanvasGroup panel) => visible == panel && panel.interactable;

        private void SwitchTo(CanvasGroup next)
        {
            visible.interactable = false;
            next.interactable = false;
            next.alpha = 0f;
            next.gameObject.SetActive(true);

            DOTween.Sequence().SetLink(gameObject)
                .Append(visible.DOFade(0f, fadeSeconds))
                .AppendCallback(() => visible.gameObject.SetActive(false))
                .Append(next.DOFade(1f, fadeSeconds))
                .OnComplete(() =>
                {
                    visible = next;
                    next.interactable = next != hud;
                    if (next == hud)
                        round.Begin();
                });
        }
    }
}
