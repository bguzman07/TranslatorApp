namespace TranslatorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tbEnglish.Text = string.Empty;
            tbTranslation.Text = string.Empty;
        }

        private bool IsCharacterVowel(string character)
        {
            if (character == "a" || character == "e" || character == "i" || character == "o" || character == "u" || character == "A" || character == "E" || character == "I" || character == "O" || character == "U")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tbEnglish.Text != "")
            {
                string text = tbEnglish.Text;
                text.Trim();

                List<string> wordsList = new List<string>(text.Split(" "));
                List<string> translatedWords = new List<string>();

                for (int i = 0; i < wordsList.Count; i++)
                {
                    string word = wordsList[i];
                    string translatedWord = word.ToLower();

                    bool isUpper = (word == word.ToUpper());
                    bool isFirstUpper = (word == Convert.ToString(word[0]).ToUpper() + word.Substring(1));
                    bool isLower = (word == word.ToLower());

                    bool hasEndPunc = char.IsPunctuation(word[word.Length - 1]);
                    char endPunc = word[word.Length - 1];

                    if (hasEndPunc)
                    {
                        translatedWord = translatedWord.Substring(0, translatedWord.Length - 1);
                    }

                    if (word.Any(char.IsDigit))
                    {
                        translatedWords.Add(word);
                        continue;
                    }
                    if (word.Any(char.IsSymbol))
                    {
                        translatedWords.Add(word);
                        continue;
                    }
                    if (word.Contains("@") || word.Contains("#"))
                    {
                        translatedWords.Add(word);
                        continue;
                    }

                    if (IsCharacterVowel(Convert.ToString(word[0])) == true)
                    {
                        translatedWord = translatedWord + "way";
                    }
                    else if (IsCharacterVowel(Convert.ToString(word[0])) == false)
                    {
                        int firstVowelPos = 0;
                        for (int j = 0; j < word.Length; j++)
                        {
                            if (IsCharacterVowel(Convert.ToString(word[j])))
                            {
                                firstVowelPos = j;
                                break;
                            }
                            else if (Convert.ToString(word[j]) == "y" || Convert.ToString(word[j]) == "Y")
                            {
                                if (j != 0)
                                {
                                    firstVowelPos = j;
                                    break;
                                }

                            }
                        }
                        translatedWord = translatedWord.Substring(firstVowelPos) + translatedWord.Substring(0, firstVowelPos) + "ay";
                    }

                    if (isFirstUpper)
                    {
                        translatedWord = translatedWord.Substring(0, 1).ToUpper() + translatedWord.Substring(1);
                    }
                    if (isUpper)
                    {
                        translatedWord = translatedWord.ToUpper();
                    }
                    if (isLower)
                    {
                        translatedWord = translatedWord.ToLower();
                    }

                    if (hasEndPunc)
                    {
                        translatedWord = translatedWord + Convert.ToString(endPunc);
                    }

                    translatedWords.Add(translatedWord);
                }
                
                tbTranslation.Text = string.Join(" ", translatedWords);
            }

            else
            {
                MessageBox.Show("Please enter your text.", "Entry Error");
            }
            

            
        }

    }
}
