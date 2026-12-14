using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    public float InvincibilityTime = 3;
    public GameObject PointPrefab;
    public Sprite FullSprite;
    public Sprite EmptySprite;
    public IngameMenu Menu;

    public bool Damaged { get { return Time.time < vulnarable; } }
    public int CurrentHP { get { return hpRn; } }

    private Image[] healthImgs;
    private int totalHp;
    private int hpRn;
    private float vulnarable = -1;
    private AgentController agent;
    private bool blinkRunning;

    private const float blinkIntermission = 0.5f;
    private const float spacing = 40;


    public void Initialize(int total, AgentController agent, LevelBundle bundle)
    {
        this.agent = agent;

        totalHp = total;
        hpRn = total;
        healthImgs = new Image[total];

        float x = (total - 1) * spacing / -2;
        for (int i = 0; i < total; i++)
        {
            GameObject insta = Instantiate(PointPrefab, transform);
            insta.GetComponent<RectTransform>().anchoredPosition += new Vector2(x, 0);
            healthImgs[i] = insta.GetComponent<Image>();
            healthImgs[i].sprite = FullSprite;
            TMP_Text healthText = insta.GetComponentInChildren<TMP_Text>();

            int rewardChange = RewardScaler.HealthReward(i + 1, total, bundle).Item1 - RewardScaler.HealthReward(i, total, bundle).Item1;
            if (rewardChange == 0) healthText.text = "";
            else healthText.text = string.Format("<sprite=1>{0}", rewardChange * (GameSaveLoader.BoughtPremium ? GameSaveLoader.PremiumMultiplier : 1));

            x += spacing;
        }
    }

    public void Substract()
    {
        if (vulnarable <= Time.time)
        {
            hpRn--;
            healthImgs[hpRn].sprite = EmptySprite;
            vulnarable = Time.time + InvincibilityTime;


            if (hpRn == 0)
            {
                Menu.Death();
            }
            else
            {
                if (!blinkRunning)
                {
                    blinkRunning = true;
                    StartCoroutine(Blink());
                }
            }
        }
    }

    private IEnumerator Blink()
    {
        bool enable = false;

        while (vulnarable > Time.time)
        {
            foreach (var sprite in agent.sprites)
            {
                sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, enable ? 1 : 0.5f);
            }

            yield return new WaitForSeconds(Mathf.Min(blinkIntermission, vulnarable - Time.time));
            enable = !enable;
        }

        foreach (var sprite in agent.sprites)
        {
            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 1);
        }

        blinkRunning = false;
    }
}
