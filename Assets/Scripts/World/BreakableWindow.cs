using UnityEngine;

namespace SevenFloorsHorror.World
{
    /// <summary>
    /// Sealed/boarded window protecting the Jinn from the Blood-Red Moon.
    /// Breaking it on the 7th night lets red moonlight flood in, weakening all Jinn in range,
    /// while alerting the Blind Sorcerer with a loud crash!
    /// </summary>
    public class BreakableWindow : MonoBehaviour
    {
        public bool IsBroken { get; private set; }
        public float MoonLightRadius = 18f;
        public GameObject BoardsVisual;
        public Light RedMoonBeamLight;

        public void BreakWindow()
        {
            if (IsBroken) return;
            IsBroken = true;

            if (BoardsVisual != null)
                BoardsVisual.SetActive(false);

            // Loud crash alerts the Blind Sorcerer
            var sorcerer = FindObjectOfType<Enemies.BlindSorcererAI>();
            if (sorcerer != null)
            {
                sorcerer.AlertBySound(transform.position);
            }

            if (Core.TimeAndMoonManager.Instance != null && Core.TimeAndMoonManager.Instance.IsBloodMoonActive)
            {
                if (RedMoonBeamLight != null)
                {
                    RedMoonBeamLight.color = new Color(1f, 0.1f, 0.1f);
                    RedMoonBeamLight.intensity = 4.5f;
                    RedMoonBeamLight.enabled = true;
                }

                // Weaken every Jinn exposed to the Blood-Red Moon
                var jinns = FindObjectsOfType<Enemies.JinnAI>();
                foreach (var jinn in jinns)
                {
                    if (Vector3.Distance(transform.position, jinn.transform.position) <= MoonLightRadius)
                    {
                        jinn.ExposeToBloodMoon();
                    }
                }

                Core.GameManager.Instance?.Notify("انكسرت النافذة! دخل ضوء القمر الأحمر الدموي وأضعف الجن، لكن الساحر سمع الصوت!");
            }
            else
            {
                Core.GameManager.Instance?.Notify("كسرت النافذة... لكن القمر الأحمر الدموي لا يظهر إلا في الليلة السابعة (نهاية الأسبوع)!");
            }
        }
    }
}
