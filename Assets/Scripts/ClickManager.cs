using UnityEngine;
using TMPro;
using System.Collections; // Necessário para usar as Coroutines (espera)

public class ClickManager : MonoBehaviour
{
    public Camera cam;
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI crosshair;

    public Color normalColor = Color.white;
    public Color hoverColor = Color.green;

    public float interactionDistance = 10f;
    public float feedbackDuration = 3f;

    private int score = 0;
    private int totalRisks;
    private bool finished = false;
    private float feedbackTimer = 0f;

    void Start()
    {
        feedbackText.text = "Encontre os riscos no ambiente";
        scoreText.text = "Pontuação: 0";

        // Busca todos os objetos que têm o script RiskObject na cena
        RiskObject[] risks = FindObjectsOfType<RiskObject>();
        totalRisks = risks.Length;

        if (crosshair != null)
        {
            crosshair.color = normalColor;
        }
    }

    void Update()
    {
        // Gerencia o tempo que a mensagem fica na tela
        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;

            if (feedbackTimer <= 0f && !finished)
            {
                feedbackText.text = "";
            }
        }

        // Se o treinamento acabou, para de processar cliques e mira
        if (finished) return;

        // Lógica do Raycast para a mira (crosshair) mudar de cor
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        bool isLookingAtClickable = false;

        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            if (hit.collider != null && hit.collider.GetComponent<RiskObject>() != null)
            {
                isLookingAtClickable = true;
            }
        }

        if (crosshair != null)
        {
            crosshair.color = isLookingAtClickable ? hoverColor : normalColor;
        }

        // Clique do mouse
        if (Input.GetMouseButtonDown(0))
        {
            HandleClick(ray);
        }
    }

    void HandleClick(Ray ray)
    {
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            RiskObject risk = hit.collider.GetComponent<RiskObject>();

            if (risk != null)
            {
                if (!risk.found)
                {
                    risk.found = true;
                    score++;

                    // Mostra a explicação do risco imediatamente
                    feedbackText.text = "Risco encontrado: " + risk.riskName + "\n" + risk.riskDescription;
                    feedbackTimer = feedbackDuration;

                    scoreText.text = "Pontuação: " + score;

                    // Verifica se era o último risco
                    if (score >= totalRisks)
                    {
                        // Inicia a espera para não apagar a explicação rápido demais
                        StartCoroutine(EsperarParaConcluir());
                    }
                }
                else
                {
                    feedbackText.text = "Você já identificou esse risco: " + risk.riskName;
                    feedbackTimer = feedbackDuration;
                }
            }
            else
            {
                feedbackText.text = "Isso não é um risco.";
                feedbackTimer = feedbackDuration;
            }
        }
    }

    // Função que faz o jogo esperar antes de mostrar a mensagem de vitória
    IEnumerator EsperarParaConcluir()
    {
        finished = true; // Bloqueia novos cliques
        
        // Espera o tempo definido no inspector (ex: 3 segundos)
        yield return new WaitForSeconds(feedbackDuration);

        // Agora sim mostra que o treinamento acabou
        feedbackText.text = "Treinamento concluído!\nVocê encontrou todos os riscos.";
    }
}