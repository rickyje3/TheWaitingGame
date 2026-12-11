using UnityEngine;
using TMPro;
using System.Linq;
using System.Collections.Generic;

public class CharacterCustomization : MonoBehaviour
{
    [SerializeField] private Renderer render;

    private int eyeID;
    private int mouthID;
    private int bodyColorID;
    private int hairColorID;

    [SerializeField] private Texture[] eyes;
    [SerializeField] private Texture[] mouths;

    private TextMeshProUGUI eyesText;
    private TextMeshProUGUI mouthsText;
    private TextMeshProUGUI bodyColorText;
    private TextMeshProUGUI hairColorText;


    private Dictionary<string, string> colors = 
        new Dictionary<string, string>
        {
            { "Black", "#000000" },
            { "White", "#FFFFFF" },
            { "Red", "#FF0000" },
            { "Green", "#00FF00" },
            { "Blue", "#0000FF" },
            { "Yellow", "#FFFF00" },
            { "Cyan", "#00FFFF" },
            { "Magenta", "#FF00FF" },
            { "Gray", "#808080" },
            { "Orange", "#FFA500" },
            { "Purple", "#800080" },
            { "Brown", "#A52A2A" },
            { "Pink", "#FFC0CB" },
            { "Lime", "#00FF00" },
            { "Teal", "#008080" },
            { "Navy", "#000080" },
            { "Maroon", "#800000" },
            { "Olive", "#808000" },
            { "Silver", "#C0C0C0" },
            { "Gold", "#FFD700" },
            { "Beige", "#F5F5DC" },
            { "Coral", "#FF7F50" },
            { "Turquoise", "#40E0D0" },
            { "Indigo", "#4B0082" },
            { "Violet", "#EE82EE" },
            { "Salmon", "#FA8072" },
            { "Chocolate", "#D2691E" },
            { "Tan", "#D2B48C" },
            { "Plum", "#DDA0DD" }
        };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
