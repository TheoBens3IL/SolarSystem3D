using TMPro;
using UnityEngine;

public class PlanetInfoPanel : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI nameText;       // Affiche le nom de la plan�te
    public TextMeshProUGUI typeText;       // Affiche le type de plan�te
    public TextMeshProUGUI distanceText;   // Distance au Soleil en km
    public TextMeshProUGUI distanceUaText; // Distance au Soleil en UA
    public TextMeshProUGUI diameterText;   // Diam�tre de la plan�te
    public TextMeshProUGUI periodText;     // P�riode orbitale en heures

    [Header("Display Settings")]
    public GameObject panelRoot;           // Racine du panel � afficher/masquer

    private void Start()
    {
        // Si n�cessaire, on peut d�marrer avec le panel ferm�
        // panelRoot.SetActive(false);
    }

    /// <summary>
    /// Met � jour le panel avec les informations de la plan�te.
    /// </summary>
    public void ShowInfo(PlanetControl planet)
    {
        if (planet == null) return;

        // G�rer l'animation d'ouverture du panel si un Animator est attach�
        if (panelRoot != null)
        {
            Animator animation = panelRoot.GetComponent<Animator>();
            if (animation != null)
            {
                bool isOpen = animation.GetBool("Display");
                animation.SetBool("Display", !isOpen);
            }
        }

        // Mise � jour des textes UI
        nameText.text = $"{planet.GetPlanetName()}";
        typeText.text = $" {planet.GetPlanetType()}";
        distanceText.text = $"{(planet.SemiMajorAxis / 1000):F2} Km";
        distanceUaText.text = $"{(planet.SemiMajorAxis / 1.496e11):F2} AU";
        diameterText.text = $"{(planet.PlanetDiameter / 1000f):N0} km";
        periodText.text = $"{planet.OrbitalPeriodDays:F1} Jours";
    }

    // Optionnel : m�thode pour cacher le panel si besoin
    // public void HideInfo()
    // {
    //     if (panelRoot != null)
    //         panelRoot.SetActive(false);
    // }
}
