using System;
using UnityEngine;

namespace SevenFloorsHorror.Systems
{
    /// <summary>
    /// Deepened in-game smartphone AI assistant ("The System" - inspired by Solo Leveling):
    /// - Stats: Level, Strength, Agility, Endurance, Jinn Soldiers count.
    /// - Provides exactly 2 escape/survival hints.
    /// - Unlimited lore/world Q&A outside the 2 hints.
    /// - Tracks a simple daily mission reward.
    /// </summary>
    public class SystemPhoneAI : MonoBehaviour
    {
        [Header("Solo Leveling Stats")]
        public int PlayerLevel { get; private set; } = 1;
        public int StrengthLevel { get; private set; } = 1;
        public int AgilityLevel { get; private set; } = 1;
        public int EnduranceLevel { get; private set; } = 1;
        public int ExperiencePoints { get; private set; }
        public int JinnSoldiersCount { get; private set; }

        [Header("Escape Hints")]
        public int HintsRemaining { get; private set; } = 2;

        [Header("Daily Quest")]
        public string ActiveQuestTitle { get; private set; } = "مهمة النظام: اهرب من الطابق السابع بتقليص حجمك";
        public bool DailyQuestClaimed { get; private set; }

        public event Action<string> OnSystemMessage;
        public event Action OnStatsUpdated;

        private readonly string[] _escapeHints =
        {
            "تلميح 1: قلّص حجمك إلى حجم نملة للهروب من الطابق السابع وتقليل الاهتزازات أمام الساحر الأعمى.",
            "تلميح 2: لا يمكنك هزيمة الجن بقوتك العادية؛ اصمد حتى الليلة السابعة (نهاية الأسبوع) واكسر نافذة لإدخال القمر الأحمر الدموي!"
        };

        public string RequestEscapeHint()
        {
            if (HintsRemaining <= 0)
            {
                string exhausted = "استهلكت تلميحي الهروب (2/2). ما زال يمكنك سؤالي عن أي معلومة في العالم أو الأعداء.";
                OnSystemMessage?.Invoke(exhausted);
                return exhausted;
            }

            int index = 2 - HintsRemaining;
            HintsRemaining--;
            string hint = _escapeHints[Mathf.Clamp(index, 0, _escapeHints.Length - 1)];
            OnSystemMessage?.Invoke(hint);
            return hint;
        }

        public string AskAnything(string question)
        {
            string q = (question ?? "").ToLowerInvariant();
            string answer;

            if (q.Contains("ساحر") || q.Contains("اعمى") || q.Contains("أعمى") || q.Contains("مالك"))
                answer = "مالك البيت ساحر أعمى لا يرى أبداً، لكنه يستشعر الاهتزازات والخطوات. كل ليلة الساعة 3:00 يقيم طقوساً دموية في وسط البيت ويزداد قوة.";
            else if (q.Contains("جن") || q.Contains("قمر") || q.Contains("نافذ"))
                answer = "الجن يملكون قدرات خارقة لا تنتهي، ونقطة ضعفهم الوحيدة هي ضوء القمر الأحمر الدموي في نهاية كل أسبوع (الليلة 7، 14، 21...). كل جني تقتله يصبح جندياً لك.";
            else if (q.Contains("سيف"))
                answer = "سيفك سيف عادي جداً بدون أي قدرات خارقة. لتتمكن من قتل الجن، ارفع قوتك عبر النظام واستفد من ضعفهم تحت القمر الأحمر.";
            else if (q.Contains("باب") || q.Contains("ثقب") || q.Contains("بحر") || q.Contains("بعد"))
                answer = "الأبواب السريالية: باب الثقب الأسود يسحبك ويقتلك فوراً، وباب قاع البحر (11 كم) يسحقك بالضغط، وباب البعد الرابع يشوّه الزمان والمكان.";
            else if (q.Contains("لوح") || q.Contains("عين") || q.Contains("رسم"))
                answer = "اللوحات على الجدران حيّة وتراقبك بعينيها؛ إذا حدّقت فيها طويلاً من مسافة قريبة فإنها تهمس بمكانك للساحر الأعمى!";
            else if (q.Contains("اكسير") || q.Contains("إكسير") || q.Contains("حياة"))
                answer = "لديك قنينة إكسير حياة مجانية تتجدد يومياً. الثانية بـ $1 (أو قنينتان بـ $2) أو مشاهدة 5 إعلانات مجاناً.";
            else
                answer = $"النظام [مستوى {PlayerLevel} | قوة {StrengthLevel} | جنود {JinnSoldiersCount}]: اسألني عن الساحر الأعمى، الجن، القمر الأحمر، اللوحات، الأبواب، أو الإكسير.";

            OnSystemMessage?.Invoke(answer);
            return answer;
        }

        public void TrainStrength()
        {
            GainExperience(50);
            Core.GameManager.Instance?.Notify($"تدربت عبر النظام: الخبرة {ExperiencePoints}/{PlayerLevel * 100}");
        }

        public void RegisterJinnSoldier()
        {
            JinnSoldiersCount++;
            GainExperience(120);
            OnStatsUpdated?.Invoke();
        }

        private void GainExperience(int amount)
        {
            ExperiencePoints += amount;
            while (ExperiencePoints >= PlayerLevel * 100)
            {
                ExperiencePoints -= PlayerLevel * 100;
                PlayerLevel++;
                StrengthLevel++;
                AgilityLevel++;
                EnduranceLevel++;
                Core.GameManager.Instance?.Notify($"ارتفع مستواك في النظام إلى المستوى {PlayerLevel}! (قوة/سرعة/تحمّل +1)");
            }
            OnStatsUpdated?.Invoke();
        }
    }
}
