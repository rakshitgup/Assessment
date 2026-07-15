using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class LetterSpawner : MonoBehaviour
{
    public LetterTile letterPrefab;
    public Transform letterParent;

    [Header("Board")]
    public int totalLetters = 6;
    public float spacing = 200f;

    [Header("Target")]
    public char targetLetter = 'A';
    public int minimumTargetLetters = 2;

    private readonly char[] alphabet =
    {
        'A','B','C','D','E','F','G','H','I','J',
        'K','L','M','N','O','P','Q','R','S','T',
        'U','V','W','X','Y','Z'
    };

    void Start()
    {
        SpawnLetters();
    }

    void SpawnLetters()
    {
        List<char> letters = new List<char>();

        // Add required target letters
        for (int i = 0; i < minimumTargetLetters; i++)
            letters.Add(targetLetter);

        // Fill remaining with random letters
        while (letters.Count < totalLetters)
        {
            char randomLetter = alphabet[Random.Range(0, alphabet.Length)];
            letters.Add(randomLetter);
        }

        // Shuffle the list
        for (int i = 0; i < letters.Count; i++)
        {
            int randomIndex = Random.Range(i, letters.Count);

            char temp = letters[i];
            letters[i] = letters[randomIndex];
            letters[randomIndex] = temp;
        }

        // Spawn letters
        for (int i = 0; i < letters.Count; i++)
        {
            LetterTile tile = Instantiate(letterPrefab, letterParent);

            tile.Setup(letters[i]);

            RectTransform rect = tile.GetComponent<RectTransform>();

            rect.anchoredPosition = new Vector2((i - (letters.Count - 1) / 2f) * spacing, 0);

            tile.transform.localScale = Vector3.zero;

            tile.transform
                .DOScale(Vector3.one, 0.5f)
                .SetEase(Ease.OutBack)
                .SetDelay(i * 0.1f);
        }
    }
}