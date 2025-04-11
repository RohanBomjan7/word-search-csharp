using NUnit.Framework;
using KSU.CIS300.WordSearch;
using System.Collections.Generic;

namespace KSU.CIS300.WordSearch.Test
{
    /// <summary>
    /// Test cases for the trie class
    /// </summary>
    public class TrieTests
    {
        #region A-Add

        /// <summary>
        /// Test adding a single character to the trie
        /// </summary>
        [Test]
        [Category("A-Add")]
        public void TestA1AddSingleChar()
        {
            Trie t = new Trie();
            t.Add("c");
            Assert.That(t.Children.ContainsKey('c'), Is.True);

            Assert.That(t.Children.Count, Is.EqualTo(1));
            Assert.That(t.Length, Is.EqualTo(0));
        }

        /// <summary>
        /// Test adding a single character word to the trie
        /// </summary>
        [Test]
        [Category("A-Add")]
        public void TestA2AddSingleCharWord()
        {
            Trie t = new Trie();
            t.Add("c");
            Assert.That(t.IsWord, Is.False);
            Assert.That(t.Children['c'].IsWord, Is.True);
            Assert.That(t.Children['c'].Length, Is.EqualTo(1));
        }

        /// <summary>
        /// Test adding a single word to the trie
        /// </summary>
        [Test]
        [Category("A-Add")]
        public void TestA3AddOneWord()
        {
            string word = "sting";
            Trie t = new Trie();
            t.Add(word);
            int length = 0;
            foreach (char c in word)
            {
                Assert.That(t.Length, Is.EqualTo(length));
                Assert.That(t.Children.ContainsKey(c), Is.True);
                Assert.That(t.IsWord, Is.False);
                length++;
                t = t.Children[c];
            }
            Assert.That(t.Length, Is.EqualTo(length));
            Assert.That(t.IsWord, Is.True);
        }

        /// <summary>
        /// Test adding multiple words to the trie
        /// </summary>
        [Test]
        [Category("A-Add")]
        public void TestA4AddMulltipleWords()
        {
            Trie t = new Trie();
            t.Add("car");
            Assert.That(t.Children.Count, Is.EqualTo(1));
            Assert.That(t.Children['c'].Children.Count, Is.EqualTo(1));
            Assert.That(t.Children['c'].Children['a'].Children.Count, Is.EqualTo(1));

            t.Add("cart");
            Assert.That(t.Children.Count, Is.EqualTo(1));
            Assert.That(t.Children['c'].Children.Count, Is.EqualTo(1));
            Assert.That(t.Children['c'].Children['a'].Children.Count, Is.EqualTo(1));


            t.Add("cat");
            Assert.That(t.Children.Count, Is.EqualTo(1));
            Assert.That(t.Children['c'].Children.Count, Is.EqualTo(1));
            Assert.That(t.Children['c'].Children['a'].Children.Count, Is.EqualTo(2));


            t.Add("cattle");
            Assert.That(t.Children.Count, Is.EqualTo(1));
            Assert.That(t.Children['c'].Children.Count, Is.EqualTo(1));
            Assert.That(t.Children['c'].Children['a'].Children.Count, Is.EqualTo(2));


            FindWord(t, "car");
            FindWord(t, "cart");
            FindWord(t, "cat");
            FindWord(t, "cattle");
        }
        #endregion A-Add

        # region B-Suffix Links

        /// <summary>
        /// Test the suffix link of the root node
        /// </summary>
        [Test]
        [Category("B-Suffix Links")]
        public void TestB1SuffixRoot()
        {
            Trie t = new Trie();
            Trie.SetAllLinks(t);
            Assert.That(t.SuffixLink, Is.Null);
        }

        /// <summary>
        /// Test the suffix link of a single character word
        /// </summary>
        [Test]
        [Category("B-Suffix Links")]
        public void TestB2SuffixSingle()
        {
            Trie t = new Trie();
            t.Add("c");
            Trie.SetAllLinks(t);
            Assert.That(t.SuffixLink, Is.Null);
            Assert.That(t, Is.SameAs(t.Children['c'].SuffixLink));
        }

        /// <summary>
        /// Test the suffix link of a single word
        /// </summary>
        [Test]
        [Category("B-Suffix Links")]
        public void TestB3SuffixSingleWord()
        {
            string word = "sting";
            Trie t, root;
            t = root = new Trie();
            t.Add(word);
            Trie.SetAllLinks(root);
            Assert.That(root.SuffixLink, Is.Null);
            foreach (char c in word)
            {
                t = t.Children[c];
                Assert.That(root, Is.SameAs(t.SuffixLink));
            }

        }

        /// <summary>
        /// Test the suffix link of two words
        /// </summary>
        [Test]
        [Category("B-Suffix Links")]
        public void TestB4SuffixTwoWords()
        {
            string[] words = new string[] { "sting", "tin" };
            Trie root = MakeTrie(words);

            CheckSuffix(root, words[0], words[1]);
        }

        /// <summary>
        /// Test the suffix link of multiple words
        /// </summary>
        [Test]
        [Category("B-Suffix Links")]
        public void TestB5SuffixMultiWords()
        {
            string[] words = new string[] { "sting", "tin", "tine", "i", "in" };
            Trie root = MakeTrie(words);

            CheckSuffix(root, words[0], words[1]);
            CheckSuffix(root, words[1], words[4]);
            CheckSuffix(root, words[2], words[4]);
            CheckSuffix(root, words[3], "");
            CheckSuffix(root, words[4], "");
        }
        #endregion

        #region C-Output Links

        /// <summary>
        /// Test the output link of the root node
        /// </summary>
        [Test]
        [Category("C-Output Links")]
        public void TestC1Output()
        {
            Trie t = new Trie();
            Trie.SetAllLinks(t);
            Assert.That(t.OutputLink, Is.Null);
        }

        /// <summary>
        /// Test the output link of a single character word
        /// </summary>
        [Test]
        [Category("C-Output Links")]
        public void TestC2OutputSingle()
        {
            Trie t = new Trie();
            t.Add("c");
            Trie.SetAllLinks(t);
            Assert.That(t.OutputLink, Is.Null);
            Assert.That(t.Children['c'].OutputLink, Is.Null);
        }

        /// <summary>
        /// Test the output link of a single word
        /// </summary>
        [Test]
        [Category("C-Output Links")]
        public void TestC3OutputTwoWords()
        {
            string[] words = new string[] { "sting", "tin" };
            Trie root = MakeTrie(words);

            Trie sting = TraverseTo(root, "sting");
            Trie stin = TraverseTo(root, "stin");
            Trie tin = TraverseTo(root, "tin");

            Assert.That(sting.OutputLink, Is.Null);
            Assert.That(tin.OutputLink, Is.Null);
            Assert.That(tin, Is.SameAs(stin.OutputLink));
        }

        /// <summary>
        /// Test the output link of multiple words
        /// </summary>
        [Test]
        [Category("C-Output Links")]
        public void TestC4OutputMultiWords()
        {
            string[] words = new string[] { "sting", "tin", "tine", "i", "in" };
            Trie root = MakeTrie(words);

            Trie sting = TraverseTo(root, "sting");
            Trie stin = TraverseTo(root, "stin");
            Trie tin = TraverseTo(root, "tin");
            Trie tine = TraverseTo(root, "tine");
            Trie i = TraverseTo(root, "i");
            Trie ti = TraverseTo(root, "ti");
            Trie sti = TraverseTo(root, "sti");
            Trie inWord = TraverseTo(root, "in");

            Assert.That(sting.OutputLink, Is.Null);
            Assert.That(tine.OutputLink, Is.Null);
            Assert.That(inWord.OutputLink, Is.Null);
            Assert.That(i.OutputLink, Is.Null);

            Assert.That(tin, Is.SameAs(stin.OutputLink));
            Assert.That(inWord, Is.SameAs(tin.OutputLink));

            Assert.That(i, Is.SameAs(sti.OutputLink));
            Assert.That(i, Is.SameAs(ti.OutputLink));
        }
        #endregion

        #region D-Find Matches

        /// <summary>
        /// Test finding a single word in the trie
        /// </summary>
        [Test]
        [Category("D-Find Matches")]
        public void TestD1FindMatchesSimple()
        {
            string[] words = new string[] { "sting" };
            Trie root = MakeTrie(words);
            List<string> found = Trie.FindMatches(root, words[0]);
            Assert.That(found.Count, Is.EqualTo(1));
            Assert.That(words[0], Is.EqualTo(found[0]));
        }

        /// <summary>
        /// Test finding two words in the trie
        /// </summary>
        [Test]
        [Category("D-Find Matches")]
        public void TestD2FindMatchesTwoWords()
        {
            string[] words = new string[] { "sting", "tin" };
            Trie root = MakeTrie(words);
            List<string> found = Trie.FindMatches(root, words[0]);
            Assert.That(found.Count, Is.EqualTo(2));
            Assert.That(found.Contains(words[0]), Is.True);
            Assert.That(found.Contains(words[1]), Is.True);
        }

        /// <summary>
        /// Test finding multiple words in the trie
        /// </summary>
        [Test]
        [Category("D-Find Matches")]
        public void TestD3FindMatchesMultiWordsIn()
        {
            string[] words = new string[] { "sting", "tin", "tine", "i", "in" };
            Trie root = MakeTrie(words);
            List<string> found = Trie.FindMatches(root, words[4]);
            Assert.That(found.Count, Is.EqualTo(2));
            Assert.That(found.Contains(words[3]), Is.True);
            Assert.That(found.Contains(words[4]), Is.True);
        }

        /// <summary>
        /// Test finding multiple words in the trie
        /// </summary>
        [Test]
        [Category("D-Find Matches")]
        public void TestD4FindMatchesMultiWordsSting()
        {
            string[] words = new string[] { "sting", "tin", "tine", "i", "in" };
            Trie root = MakeTrie(words);
            List<string> found = Trie.FindMatches(root, words[0]);
            Assert.That(found.Count, Is.EqualTo(4));
            Assert.That(found.Contains(words[0]), Is.True);
            Assert.That(found.Contains(words[1]), Is.True);
            Assert.That(found.Contains(words[3]), Is.True);
            Assert.That(found.Contains(words[4]), Is.True);
        }

        /// <summary>
        /// Test finding multiple words in the trie
        /// </summary>
        [Test]
        [Category("D-Find Matches")]
        public void TestD5FindMatchesMultiWordsTine()
        {
            string[] words = new string[] { "sting", "tin", "tine", "i", "in" };
            Trie root = MakeTrie(words);
            List<string> found = Trie.FindMatches(root, words[2]);
            Assert.That(found.Count, Is.EqualTo(4));
            Assert.That(found.Contains(words[1]), Is.True);
            Assert.That(found.Contains(words[2]), Is.True);
            Assert.That(found.Contains(words[3]), Is.True);
            Assert.That(found.Contains(words[4]), Is.True);
        }
        #endregion D-Find Matches

        #region helper methods

        /// <summary>
        /// Helper method to traverse to a specific node in the trie
        /// </summary>
        /// <param name="t">Trie to traverse</param>
        /// <param name="prefix">Word prefix</param>
        /// <returns>Trie that represents the prefix</returns>
        private Trie TraverseTo(Trie t, string prefix)
        {
            foreach (char c in prefix)
            {
                t = t.Children[c];
            }
            return t;
        }

        /// <summary>
        /// Check the suffix link between two words
        /// </summary>
        /// <param name="root">Root trie</param>
        /// <param name="word1">first word</param>
        /// <param name="word2">second word</param>
        private void CheckSuffix(Trie root, string word1, string word2)
        {
            Assert.That(root.SuffixLink, Is.Null);
            Trie t, comp;
            t = comp = root;
            int i = 0;
            foreach (char c in word1)
            {
                t = t.Children[c];
                Assert.That(comp, Is.SameAs(t.SuffixLink));
                if (i < word2.Length)
                {
                    comp = comp.Children[word2[i]];
                    i++;
                }
                else
                {
                    comp = root;
                }
            }
        }

        /// <summary>
        /// Create a trie from a list of words
        /// </summary>
        /// <param name="words">Words to add</param>
        /// <returns>Trie with all words added</returns>
        private Trie MakeTrie(string[] words)
        {
            Trie root = new Trie();
            foreach (string word in words)
            {
                root.Add(word);
            }
            Trie.SetAllLinks(root);
            return root;
        }

        /// <summary>
        /// Searches the given trie for the word
        /// </summary>
        /// <param name="t">the trie to search</param>
        /// <param name="word">the word to find</param>
        private void FindWord(Trie t, string word)
        {
            int length = 0;
            foreach (char c in word)
            {
                Assert.That(length, Is.EqualTo(t.Length));
                Assert.That(t.Children.ContainsKey(c), Is.True);
                length++;
                t = t.Children[c];
            }
            Assert.That(length, Is.EqualTo(t.Length));
            Assert.That(t.IsWord, Is.True);
        }
        #endregion
    }
}