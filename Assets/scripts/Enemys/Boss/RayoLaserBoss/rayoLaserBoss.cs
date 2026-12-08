using System.Collections;
using UnityEngine;

enum RayoBossState
{
    ONESIDE,BOTHSIDES,DEAD,CANSADO,LASERINFERN,DAWNLASER
}
public class rayoLaserBoss : EnemyController
{
    [SerializeField]private RayoBossState state;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject LaserPrefab;
    [SerializeField] private Transform[] LaserSpawn;
    [Header("Laser normal")]
    [SerializeField] private float TiempoLaserSlide;
    [SerializeField] private float TiempoIrDescanso = 0.5f;
    [SerializeField] private Transform PuntoDescanso;
    [SerializeField] private float anguloObjetivo;


    [Header("Barrido centro -> fuera")]
    [SerializeField] private Transform LaserCentro;          
    [SerializeField] private float anguloInicioBarrido = -90f; 
    [SerializeField] private float anguloFinalBarrido = -10f;  
    [SerializeField] private float TiempoBarrido = 2f;
    [SerializeField] private int pasadasBarrido = 1;
    
    [Header("DangerSings")]
    [SerializeField] private float flashTime = 0.5f;
    [SerializeField] private GameObject DangerSingsL,DangerSingsR,DangerSingsC;

    [SerializeField] private ParticleSystem laserParticles;

    [Header("Sonidos")]
    [SerializeField] private AudioClip warningSound;
    [SerializeField] private AudioClip chargeSound;
    [SerializeField] private AudioClip laserSound;
    [SerializeField] private AudioClip bossHitSound;
    [SerializeField] private AudioClip bossDeathSound;
    [SerializeField] private AudioClip restSound;






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ChangeState(RayoBossState.LASERINFERN);
    }

    private void ChangeState(RayoBossState newBossEstate)
    {
        this.state = newBossEstate;

        //LoockTo(player.transform); PQ SI NO LAS SEÑALES SE IMBIERTEN
        switch (state)
        {
            case RayoBossState.ONESIDE:
                StartCoroutine(oneSideRayoLaser());
                break;
            case RayoBossState.BOTHSIDES:
                StartCoroutine(BothSidesLaser());
                break;
            case RayoBossState.LASERINFERN:
                StartCoroutine(LaserInfern(20));
                break;
            case RayoBossState.DEAD:
                StartCoroutine(Dead());
                break;
            case RayoBossState.CANSADO:
                StartCoroutine(Descanso());
                break;
            case RayoBossState.DAWNLASER:
                StartCoroutine(BarridoCentro());
                break;
            default:
                break;
        }
    }

    IEnumerator oneSideRayoLaser()
    {
        int RandomSide = Random.Range(0, 2);

        if (RandomSide == 0)
            StartCoroutine(WarningLigth(DangerSingsR));
        else
            StartCoroutine(WarningLigth(DangerSingsL));
        
        yield return new WaitForSeconds(1);
        anim.SetBool("Attack",true);
        yield return new WaitForSeconds(0.6f);   
        yield return StartCoroutine(RayoLaser(LaserSpawn[(int)RandomSide], anguloObjetivo));
        anim.SetBool("Attack",false);

        newAttack();
    }

    IEnumerator BothSidesLaser()
    {
        StartCoroutine(WarningLigth(DangerSingsR));
        StartCoroutine(WarningLigth(DangerSingsL));
        yield return new WaitForSeconds(1);
        anim.SetBool("Attack",true);
        yield return new WaitForSeconds(0.6f);
        StartCoroutine(RayoLaser(LaserSpawn[0], 75));
        yield return StartCoroutine(RayoLaser(LaserSpawn[1], 75));
        anim.SetBool("Attack",false);

        newAttack();
    }

    IEnumerator Descanso()
    {
        AudioManager.instance.PlaySfx(restSound);
        yield return new WaitForSeconds(.2f);
        float elapse = 0;
        while (elapse < TiempoIrDescanso)
        {
            elapse += Time.deltaTime;
            this.transform.position = Vector3.Lerp(transform.position, PuntoDescanso.position, elapse / TiempoIrDescanso);
            yield return null;
        }
        this.transform.position = PuntoDescanso.position;
        elapse = 0;
        yield return new WaitForSeconds(1.5f);
        Vector3 target = new Vector3(this.transform.position.x, this.transform.position.y+3, this.transform.position.z);
        while (elapse < TiempoIrDescanso)
        {
            elapse += Time.deltaTime;
            this.transform.position = Vector3.Lerp(transform.position, target, elapse / TiempoIrDescanso);
            yield return null;
        }
        this.transform.position = target;
        
        newAttack();
        
    }

    IEnumerator RayoLaser(Transform SpawnSide , float laserAngle)
    {
        
        yield return new WaitForSeconds(1f);
        AudioManager.instance.PlaySfx(laserSound);
        laserParticles.Play();
        GameObject laser = Instantiate(LaserPrefab, SpawnSide.position, SpawnSide.rotation);

        float yRotation = laser.transform.eulerAngles.y;   
        float elapse = 0f;
        float startRotation = laser.transform.eulerAngles.z;
        float targetRotation = laserAngle;

        while (elapse < TiempoLaserSlide)
        {
            elapse += Time.deltaTime;
            float t = elapse / TiempoLaserSlide;

            float lerpRotation = Mathf.LerpAngle(startRotation, targetRotation, t);
            laser.transform.rotation = Quaternion.Euler(0, yRotation, lerpRotation);
            yield return null;
        }

        laser.transform.rotation = Quaternion.Euler(0, yRotation, targetRotation);
        laserParticles.Stop();
        Destroy(laser);
    }

    IEnumerator LaserInfern(int laserCuantit)
    {
        StartCoroutine(WarningLigth(DangerSingsR));
        StartCoroutine(WarningLigth(DangerSingsL));
        yield return new WaitForSeconds(1f);
        anim.SetBool("Attack",true);
        AudioManager.instance.PlaySfx(chargeSound);
        float t = 0f;
        while (t < 1.3f) // carga el jefe tiembla
        {
            t += Time.deltaTime;
            float fuerza = t / 2f;
            transform.position += (Vector3)Random.insideUnitCircle * fuerza * 0.1f;
            Camera.main.GetComponent<CaneraController>().StartShacke(1,20,.01f,1);;
            yield return null;
        }
        for (int i = 0; i < laserCuantit; i++)
        {
            float random = Random.Range(0.02f, 0.1f);
            int RandomSide = Random.Range(0, 2);
            StartCoroutine(RayoLaser(LaserSpawn[(int)RandomSide], 75));
            yield return new WaitForSeconds(random);
        }
        yield return new WaitForSeconds(3f);
        anim.SetBool("Attack",false);
        ChangeState(RayoBossState.CANSADO);
    }
    IEnumerator BarridoCentro()
    {
        yield return new WaitForSeconds(1);
        AudioManager.instance.PlaySfx(laserSound);
        anim.SetBool("Attack", true);
        StartCoroutine(WarningLigth(DangerSingsC));
        yield return new WaitForSeconds(0.6f);

        for (int i = 0; i < pasadasBarrido; i++)
        {
            // Un láser hacia cada lado, a la vez
            StartCoroutine(LaserBarrido(LaserCentro.position, 0f));
            yield return StartCoroutine(LaserBarrido(LaserCentro.position, 180f));
            yield return new WaitForSeconds(0.3f);
        }

        anim.SetBool("Attack", false);
        newAttack();
    }

    IEnumerator LaserBarrido(Vector3 posicion, float yRotation)
    {
        yield return new WaitForSeconds(0.5f); // aviso antes de disparar
        laserParticles.Play();
        GameObject laser = Instantiate(LaserPrefab, posicion, Quaternion.Euler(0, yRotation, anguloInicioBarrido));

        float elapse = 0f;
        while (elapse < TiempoBarrido)
        {
            elapse += Time.deltaTime;
            float t = elapse / TiempoBarrido;
            float z = Mathf.LerpAngle(anguloInicioBarrido, anguloFinalBarrido, t);
            laser.transform.rotation = Quaternion.Euler(0, yRotation, z);
            yield return null;
        }
        laserParticles.Stop();
        Destroy(laser);
    }


    IEnumerator WarningLigth(GameObject Saing)
    {
        AudioManager.instance.PlaySfx(warningSound);
        Saing.SetActive(true);

        SpriteRenderer sr = Saing.GetComponent<SpriteRenderer>();

        float elapsed = 0f;

        while (elapsed < flashTime)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.05f);
            elapsed += 0.05f;

            sr.color = Color.white;
            yield return new WaitForSeconds(0.05f);
            elapsed += 0.05f;
        }

        Saing.SetActive(false);
    }

    public override void GetDamage(float damage)
    {
        if (IsDead) return;
        Life -= damage;
        if (this.Life <= 0)
        {
            AudioManager.instance.PlaySfx(bossDeathSound);
            IsDead = true;
            anim.SetBool("Dead", true);
            ChangeState(RayoBossState.DEAD);
        }
        else
        {
            AudioManager.instance.PlaySfx(bossHitSound);
            anim.SetTrigger("hit");
        }
    }

    IEnumerator Dead()
    {

        DangerSingsL.SetActive(false);
        DangerSingsR.SetActive(false);
        DangerSingsC.SetActive(false);
        yield return new WaitForSeconds(2f);
        GameObject.Find("LvlManager").GetComponent<LvlManager>().winGame();
        Destroy(this.gameObject);
    }

    public override void GetHit(Vector3 dirHit)
    {
        return;
    }

    public void StartFight()
    {
        ChangeState(RayoBossState.LASERINFERN);
    }

    private void newAttack()
    {
        RayoBossState[] ataques = { RayoBossState.ONESIDE, RayoBossState.BOTHSIDES, RayoBossState.DAWNLASER, RayoBossState.CANSADO,RayoBossState.LASERINFERN };
        ChangeState(ataques[Random.Range(0, ataques.Length)]);
    }
    private void LoockTo(Transform target)
    {
        if (target.position.x > transform.position.x) this.transform.eulerAngles = Vector3.zero;// derecha
        else this.transform.eulerAngles = new Vector3(0, 180, 0);
    }
}
