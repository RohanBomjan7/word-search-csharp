using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KSU.CIS300.WordSearch
{
    /// <summary>
    /// Main form for the Linear Word Search Game application
    /// </summary>
    public partial class UserInterface : Form
    {
        /// <summary>
        /// Trie data structure for word storage
        /// </summary>
        private Trie _root = new Trie();
        /// <summary>
        /// Current text being searched
        /// </summary>
        private string _currentText = "";
        /// <summary>
        /// Track found words
        /// </summary>
        private Dictionary<string, bool> _foundWords = new Dictionary<string, bool>();
        /// <summary>
        /// Total possible matches in current text
        /// </summary>
        private int _totalMatches = 0;

        /// <summary>
        /// Load Dictionary button
        /// </summary>
        private Button _btnLoad = new Button();
        /// <summary>
        ///  New Letters button
        /// </summary>
        private Button _btnNew = new Button();
        /// <summary>
        /// Give Up button
        /// </summary>
        private Button _btnGiveUp = new Button();
        /// <summary>
        /// Check Selection button
        /// </summary>
        private Button _btnCheck = new Button();
        /// <summary>
        /// Panel for letter display
        /// </summary>
        private FlowLayoutPanel _panelLetters = new FlowLayoutPanel();
        /// <summary>
        /// List of found words
        /// </summary>
        private ListBox _listMatches = new ListBox();
        /// <summary>
        /// Status label showing match count
        /// </summary>
        private Label _lblStatus = new Label(); 

        /// <summary>
        /// Initializes the game interface
        /// </summary>
        public UserInterface()
        {
            InitializeUI();
            SetupEventHandlers();
        }

        /// <summary>
        /// Sets up the initial UI layout and controls
        /// </summary>
        private void InitializeUI()
        {
            // Configure main form properties
            this.Text = "Linear Word Search Game";
            this.ClientSize = new Size(600, 400);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Configure Load Dictionary button
            _btnLoad.Text = "Load Dictionary";
            _btnLoad.Location = new Point(10, 10);
            _btnLoad.Size = new Size(110, 30);

            // Configure New Letters button
            _btnNew.Text = "New Letters";
            _btnNew.Location = new Point(130, 10);
            _btnNew.Size = new Size(110, 30);
            _btnNew.Enabled = false;

            // Configure Give Up button
            _btnGiveUp.Text = "Give Up";
            _btnGiveUp.Location = new Point(250, 10);
            _btnGiveUp.Size = new Size(110, 30);
            _btnGiveUp.Enabled = false;

            // Configure Check Selection button
            _btnCheck.Text = "Check Selection";
            _btnCheck.Location = new Point(370, 10);
            _btnCheck.Size = new Size(110, 30);
            _btnCheck.Enabled = false;

            // Configure letters panel
            _panelLetters.Location = new Point(10, 50);
            _panelLetters.Size = new Size(580, 50);
            _panelLetters.BorderStyle = BorderStyle.FixedSingle;
            _panelLetters.BackColor = Color.White;
            _panelLetters.AutoScroll = true;
            _panelLetters.WrapContents = false;

            // Configure matches list box
            _listMatches.Location = new Point(10, 120);
            _listMatches.Size = new Size(580, 200);
            _listMatches.MultiColumn = true;

            // Configure status label
            _lblStatus.Location = new Point(10, 330);
            _lblStatus.Size = new Size(580, 20);
            _lblStatus.Text = "0 of 0 Matches Found";
            _lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            // Add all controls to the form
            this.Controls.AddRange(new Control[] {
                _btnLoad, _btnNew, _btnGiveUp, _btnCheck,
                _panelLetters, _listMatches, _lblStatus
            });
        }

        /// <summary>
        /// Sets up event handlers for UI controls
        /// </summary>
        private void SetupEventHandlers()
        {
            _btnLoad.Click += LoadDictionary;
            _btnNew.Click += NewLetters;
            _btnGiveUp.Click += GiveUp;
            _btnCheck.Click += CheckSelection;
        }

        /// <summary>
        /// Handles loading dictionary files into the trie
        /// </summary>
        /// <param name="sender">se</param>
        /// <param name="e">e</param>
        private void LoadDictionary(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // Initialize new trie
                    _root = new Trie();

                    // Read each word from file and add to trie
                    foreach (string word in File.ReadAllLines(dialog.FileName))
                    {
                        if (!string.IsNullOrWhiteSpace(word))
                            _root.Add(word.Trim().ToLower());
                    }

                    // Build suffix and output links
                    Trie.SetAllLinks(_root);

                    // Enable New Letters button
                    _btnNew.Enabled = true;
                }
            }
        }

        /// <summary>
        /// Handles starting a new game with user-provided text
        /// </summary>
        /// <param name="sender">se</param>
        /// <param name="e">e</param>
        private void NewLetters(object sender, EventArgs e)
        {
            using (TextPrompt prompt = new TextPrompt())
            {
                if (prompt.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(prompt.Word))
                {
                    // Clear previous game state
                    _panelLetters.Controls.Clear();
                    _listMatches.Items.Clear();
                    _foundWords.Clear();
                    _totalMatches = 0;

                    // Store the new text in lowercase
                    _currentText = prompt.Word.ToLower();

                    // Calculate label width based on text length
                    int labelWidth = Math.Max(40, 550 / _currentText.Length);

                    // Create a label for each character in the text
                    foreach (char c in _currentText)
                    {
                        Label letterLabel = new Label
                        {
                            Text = c.ToString().ToLower(), // Display lowercase letters
                            Size = new Size(labelWidth, 46), // Fixed size for each letter
                            Font = new Font("Consolas", 16, FontStyle.Bold),
                            BackColor = Color.Beige,
                            ForeColor = Color.Black,
                            BorderStyle = BorderStyle.FixedSingle,
                            TextAlign = ContentAlignment.MiddleCenter,
                            Margin = new Padding(0),
                            Padding = new Padding(0),
                            AutoSize = false
                        };
                        letterLabel.Click += LetterClick;
                        _panelLetters.Controls.Add(letterLabel);
                    }

                    // Find all possible word matches in the text
                    List<string> matches = Trie.FindMatches(_root, _currentText);
                    foreach (string match in matches)
                    {
                        if (!_foundWords.ContainsKey(match))
                        {
                            _foundWords.Add(match, false);
                            _totalMatches++;
                        }
                    }

                    // Update UI with match information
                    _lblStatus.Text = $"0 of {_totalMatches} Matches Found";
                    _btnGiveUp.Enabled = _totalMatches > 0;
                    _btnCheck.Enabled = _totalMatches > 0;
                }
            }
        }

        /// <summary>
        /// Handles clicking on letter labels to select/deselect them
        /// </summary>
        /// <param name="sender">se</param>
        /// <param name="e">e</param>
        private void LetterClick(object sender, EventArgs e)
        {
            Label clickedLabel = (Label)sender;

            // Toggle selection state
            clickedLabel.BackColor = clickedLabel.BackColor == Color.Beige
                ? Color.BurlyWood
                : Color.Beige;
            clickedLabel.BorderStyle = clickedLabel.BorderStyle == BorderStyle.FixedSingle
                ? BorderStyle.Fixed3D
                : BorderStyle.FixedSingle;
        }

        /// <summary>
        /// Validates and checks the user's selected letters against the dictionary
        /// </summary>
        /// <param name="sender">se</param>
        /// <param name="e">e</param>
        private void CheckSelection(object sender, EventArgs e)
        {
            // Get all selected letter labels
            List<Label> selected = new List<Label>();
            foreach (Control c in _panelLetters.Controls)
            {
                if (c is Label lbl && lbl.BackColor == Color.BurlyWood)
                {
                    selected.Add(lbl);
                }
            }

            // Validate that at least one letter is selected
            if (selected.Count == 0)
            {
                MessageBox.Show("Please select at least one letter.", "No Selection");
                return;
            }

            // Check if selected letters are consecutive
            bool consecutive = true;
            for (int i = 1; i < selected.Count; i++)
            {
                if (_panelLetters.Controls.GetChildIndex(selected[i]) !=
                    _panelLetters.Controls.GetChildIndex(selected[i - 1]) + 1)
                {
                    consecutive = false;
                    break;
                }
            }

            if (!consecutive)
            {
                MessageBox.Show("Selected letters must be next to each other.", "Invalid Selection");
                return;
            }

            // Build word from selected letters
            string word = "";
            foreach (Label lbl in selected)
            {
                word += lbl.Text.ToLower();
            }

            // Check if word exists in dictionary
            if (_foundWords.ContainsKey(word))
            {
                if (_foundWords[word])
                {
                    MessageBox.Show("You already found this word!", "Duplicate");
                }
                else
                {
                    // Mark word as found and update UI
                    _foundWords[word] = true;
                    _listMatches.Items.Add(word);
                    _lblStatus.Text = $"{_listMatches.Items.Count} of {_totalMatches} Matches Found";

                    // Check for win condition
                    if (_listMatches.Items.Count == _totalMatches)
                    {
                        MessageBox.Show("Congratulations! You found all words!", "Game Won");
                        _btnGiveUp.Enabled = false;
                        _btnCheck.Enabled = false;
                    }
                }
            }
            else
            {
                MessageBox.Show("This is not a valid word in the dictionary.", "Invalid Word");
            }

            // Reset all letter selections
            foreach (Control c in _panelLetters.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.BackColor = Color.Beige;
                    lbl.BorderStyle = BorderStyle.FixedSingle;
                }
            }
        }

        /// <summary>
        /// Handles the Give Up action, revealing all remaining words
        /// </summary>
        /// <param name="sender">se</param>
        /// <param name="e">e</param>
        private void GiveUp(object sender, EventArgs e)
        {
            // Add all unfound words to matches list
            foreach (var kvp in _foundWords)
            {
                if (!kvp.Value && !_listMatches.Items.Contains(kvp.Key))
                {
                    _listMatches.Items.Add(kvp.Key);
                }
            }

            // Disable game controls
            _btnGiveUp.Enabled = false;
            _btnCheck.Enabled = false;

            // Reset all letter selections
            foreach (Control c in _panelLetters.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.BackColor = Color.Beige;
                    lbl.BorderStyle = BorderStyle.FixedSingle;
                }
            }
        }
    }
}