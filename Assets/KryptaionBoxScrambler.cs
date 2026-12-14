using TMPro;
using UnityEngine;

public class kryptaion : MonoBehaviour
{
    public TMP_InputField inputBox;
    public TMP_FontAsset normalFont;
    public TMP_FontAsset wingdingsFont;

    [Range(0, 25)]
    public int rotorShift = 5;

    private bool _isUpdating = false;

    public void encrypt()
    {
        char[] letters = inputBox.text.ToCharArray();

        for (int i = 0; i < letters.Length; i++)
        {
            char c = char.ToUpper(letters[i]); 
            if (c>= 'A' && c<= 'Z')
            {
                letters[i] = (char)(((c - 'A' + rotorShift) % 26) + 'A');
            }
        }

        inputBox.text = new string(letters);
        inputBox.textComponent.font = wingdingsFont;
    }

    public void Decrypt()
    {
        char[] letters = inputBox.text.ToCharArray();

        for(int i = 0; i <letters.Length; i++)
        {
            char c = char.ToUpper(letters[i]);
            if (c>= 'A' && c <= 'Z')
            {
                letters[i] = (char)(((c - 'A' - rotorShift + 26) % 26) + 'A');
            }
        }

        inputBox.text = new string(letters);
        inputBox.textComponent.font = normalFont;
    }

    void Start()
    {
        inputBox.onValueChanged.AddListener(ScrambleInPlace);
    }

    private void ScrambleInPlace(string currentText)
    {
        // Prevent an infinite loop when we modify the text via code
        if (_isUpdating || string.IsNullOrEmpty(currentText)) return;

        _isUpdating = true;

        // Grab the last character typed and shift it
        char lastChar = char.ToUpper(currentText[currentText.Length - 1]);
        if (lastChar >= 'A' && lastChar <= 'Z')
        {
            char shifted = (char)(((lastChar - 'A' + rotorShift) % 26) + 'A');
            inputBox.text = currentText.Substring(0, currentText.Length - 1) + shifted;
            inputBox.caretPosition = inputBox.text.Length;
        }

        _isUpdating = false;
    }
}