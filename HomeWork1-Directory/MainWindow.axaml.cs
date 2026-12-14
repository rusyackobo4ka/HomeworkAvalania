using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Linq;
using System.Text;

namespace TestApp;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, string[]> RusEngDir = new();
    StringBuilder resultText = new();
    const string dictionaryFilePath = "Dictionary.txt";
    public MainWindow()
    {
        InitializeComponent();
        InstializeRusEngDir();
        
        
    }
    
    private void InstializeRusEngDir()
    {
        foreach (var line in File.ReadLines("Dictionary.txt"))
        {
            var parts = line.Split('=');
            if (parts.Length != 2) continue;
            
            RusEngDir[parts[0].Trim()] = parts[1]
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        }
    }

    private void TextChangedRussianWord(object? sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(TextBoxRussianWord.Text))
        {
            string russianWord = TextBoxRussianWord.Text.ToLower();
            
            var matches = RusEngDir.Keys
                .Where(word => word.StartsWith(russianWord, StringComparison.OrdinalIgnoreCase));

            TextBlockHint.Text = string.Join(", ", matches);
            
                if (RusEngDir.ContainsKey(russianWord))
                {
                    var result = RusEngDir[russianWord];
                    for (int i = 0; i < result.Length; i++)
                    {
                        if (i > 0) resultText.Append(", ");
                        resultText.Append(result[i]);
                    }

                    TextBlockEnglandWord.Text = resultText.ToString();
                    resultText.Clear();
                }
                else
                {
                    TextBlockEnglandWord.Text = string.Empty;
                }
                
            
        }
        else
        {
            TextBlockHint.Text = "Начните вводить текст";
        }

        

    }
}