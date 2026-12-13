using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Unity.Burst.Intrinsics.X86.Avx;

public class MerchantScript : MonoBehaviour
{
    [SerializeField] private GameObject merchantCamvas;
    [SerializeField] private int damegeCost, defenceCost;
    [SerializeField] private TextMeshProUGUI damageTextCost,defenceTextCost,CurrentMoney;
    [SerializeField] private GameObject DefencePanel,attackPanel,conversacionPanel;
    [SerializeField] private GameObject DefenceLock,attackLock;
    [SerializeField] private GameObject interactueIcon;
    [SerializeField] private Color FlashBadColor,flashGoodColor;
    private bool Islocked = true;
    private bool canInteractue = false;
    private PJController pjController;
    private Vector3 defenceInitPos, attackInitPos,defenceLockInitPos,attackLockInitPos;
    
    [SerializeField] private TextMeshProUGUI textoQuest;
    [SerializeField] private string questText,questGetedText,questCompleted;

    [Header("Sonidos")]
    [SerializeField] private AudioClip buySound;
    [SerializeField] private AudioClip errorSound;
    [SerializeField] private AudioClip lockedSound;
    private int baseDamageCost, baseDefenceCost;


    private bool PrimeraVez = false;
    private void Start()
    {
        damageTextCost.text = damegeCost.ToString();
        defenceTextCost.text = defenceCost.ToString();
        defenceInitPos = DefencePanel.transform.position;
        attackInitPos = attackPanel.transform.position;
        attackLockInitPos = attackLock.transform.position;
        defenceLockInitPos = DefenceLock.transform.position;

        baseDamageCost = damegeCost;
        baseDefenceCost = defenceCost;

        // Recalcular el precio según las compras ya hechas
        damegeCost = baseDamageCost;
        for (int i = 1; i <= GameManager.instance.gameData.TimesBuyAttack; i++)
            damegeCost *= i;

        defenceCost = baseDefenceCost;
        for (int i = 1; i <= GameManager.instance.gameData.TimesBuyDefence; i++)
            defenceCost *= i;

        UpdateUI();
        
        if (!Islocked)
        {
            DefenceLock.SetActive(false);
            attackLock.SetActive(false);
        }
    }

    private void Update()
    {
        if (canInteractue)
        {
            if (Input.GetButtonDown("interactue"))
            {
                enterShop();
                interactueIcon.SetActive(false);
                canInteractue = false;
            }
        }
    }


    public void buyDamage()
    {
        if (Islocked)
        {
            AudioManager.instance.PlaySfx(lockedSound);
            StartCoroutine(ShackeObject(attackLock,attackLockInitPos));
            giveQuest();
            return;
        }
        if (GameManager.instance.gameData.Currency >= damegeCost)
        {
            AudioManager.instance.PlaySfx(buySound);
            GameManager.instance.gameData.Currency -= damegeCost;
            GameManager.instance.gameData.Dmg += 1;
            GameManager.instance.gameData.TimesBuyAttack++;
            damegeCost *= GameManager.instance.gameData.TimesBuyAttack;

            GameObject.Find("LvlManager").GetComponent<LvlManager>().UpdateCurrencyCount();

            StartCoroutine(Flash(attackPanel,flashGoodColor));
            UpdateUI();
        }
        else
        {
            AudioManager.instance.PlaySfx(errorSound);
            StartCoroutine(ShackeObject(attackPanel,attackInitPos));
            StartCoroutine(Flash(attackPanel,FlashBadColor));
        }
    }

    public void buyDefence()
    {
        if (Islocked)
        {
            AudioManager.instance.PlaySfx(lockedSound);
            StartCoroutine(ShackeObject(DefenceLock,defenceLockInitPos));
            giveQuest();
            return;
        }
        if (GameManager.instance.gameData.Currency >= defenceCost)
        {
            AudioManager.instance.PlaySfx(buySound);
            GameManager.instance.gameData.Currency -= defenceCost;
            GameManager.instance.gameData.MaxLife += 3;
            GameManager.instance.gameData.Life += 3;
            GameManager.instance.gameData.TimesBuyDefence++;
            defenceCost *= GameManager.instance.gameData.TimesBuyDefence;

            GameObject.Find("LvlManager").GetComponent<LvlManager>().UpdateCurrencyCount();

            StartCoroutine(Flash(DefencePanel,flashGoodColor));
            UpdateUI();
        }
        else
        {
            AudioManager.instance.PlaySfx(errorSound);
            StartCoroutine(ShackeObject(DefencePanel,defenceInitPos));
            StartCoroutine(Flash(DefencePanel,FlashBadColor));
        }
    }
    public void closeShop()
    {
        merchantCamvas.SetActive(false);
        pjController.CanMove(true);
    }

    public void enterShop()
    {
        if (!GameManager.instance.gameData.IsQuestCompleted)
        {
            UpdateUI();
            merchantCamvas.SetActive(true);
            pjController.CanMove(false);
        }
        else
        {
            questCompletetMensage();
        }
        if (!Islocked)
        {
            DefenceLock.SetActive(false);
            attackLock.SetActive(false);
        }
    }
    
    IEnumerator ShackeObject(GameObject Object,Vector3 Tinit)
    {
        float elapsed = 0f;
        while (elapsed < 0.1f)//iterar durante 0.1s
        {
            float Ry = UnityEngine.Random.Range(Object.transform.position.y - 2, Object.transform.position.y + 2);
            float Rx = UnityEngine.Random.Range(Object.transform.position.x - 2, Object.transform.position.x + 2);
            Object.transform.position = new Vector3(Rx, Ry, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        elapsed = 0f;
        while (elapsed < 0.1f)//iterar durante 0.1s
        {
            float ActPosx = Mathf.Lerp(Object.transform.position.x, Tinit.x, Time.deltaTime * 10);
            float ActPosyt = Mathf.Lerp(Object.transform.position.y, Tinit.y, Time.deltaTime * 10);
            Object.transform.position = new Vector3(ActPosx, ActPosyt, 0);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Object.transform.position = Tinit;
    }
    IEnumerator Flash(GameObject Bar,Color color)
    {
        float elapsed = 0f;

        Image[] images = Bar.GetComponentsInChildren<Image>();

        while (elapsed < 0.2f)
        {
            foreach (Image img in images)
                img.color = color;

            yield return new WaitForSeconds(0.1f);

            foreach (Image img in images)
                img.color = Color.white;

            yield return new WaitForSeconds(0.1f);

            elapsed += 0.2f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            interactueIcon.SetActive(true);
            canInteractue =  true;
            pjController = other.gameObject.GetComponent<PJController>();
        }
    }

    private void UpdateUI()
    {
        CurrentMoney.text = GameManager.instance.gameData.Currency.ToString();
        
        damageTextCost.text = damegeCost.ToString();
        defenceTextCost.text = defenceCost.ToString();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            interactueIcon.SetActive(false);
            canInteractue = false;
            // pjController = null;
        }
    }

    private void giveQuest()
    {
        if (GameManager.instance.gameData.IsQuestGiven)
        {
            // texto de recordatorio
            textoQuest.text = questGetedText;
            conversacionPanel.SetActive(true);
            merchantCamvas.SetActive(false);

        }
        else
        {
            PrimeraVez = true;
            GameManager.instance.gameData.IsQuestGiven = true;
            //texto de quest
            textoQuest.text = questText;
            conversacionPanel.SetActive(true);
            merchantCamvas.SetActive(false);
            GameManager.instance.gameData.CanBrakeWalls = true;
        }
    }

    private void questCompletetMensage()
    {
        textoQuest.text = questCompleted;
        Islocked = false;
        conversacionPanel.SetActive(true);
    }
    
    public void exitConversationPanel()
    {
        conversacionPanel.SetActive(false);
        pjController.CanMove(false);
        if (GameManager.instance.gameData.IsQuestCompleted)
        {
            Islocked = false;
            UpdateUI();
            merchantCamvas.SetActive(true);
            pjController.CanMove(false);
        }
        else
        {
            canInteractue = false;
            if (PrimeraVez)
            {
                PrimeraVez = false;
                String tmp = "Has desbloqueado el ataque Fuerte, ahora puedes romper paredes, Click derecho";
                GameObject.Find("LvlManager").GetComponent<LvlManager>().SowMensage(tmp);
            }
        }
    }
    
    
}
