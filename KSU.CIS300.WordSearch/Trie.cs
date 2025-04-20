using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSU.CIS300.WordSearch
{
    /// <summary>
    /// Represents a node in a trie data structure for the Aho-Corasick algorithm
    /// </summary>
    public class Trie
    {
        /// <summary>
        /// Indicates whether this node represents the end of a word in the dictionary
        /// </summary>
        public bool IsWord { get; private set; }

        /// <summary>
        /// The length of the string from root to this node
        /// </summary>
        public int Length { get; private set; }

        /// <summary>
        /// Child nodes keyed by character
        /// </summary>
        public Dictionary<char, Trie> Children { get; private set; }

        /// <summary>
        /// Suffix/failure link for the Aho-Corasick algorithm
        /// </summary>
        public Trie SuffixLink { get; private set; }

        /// <summary>
        /// Output link for the Aho-Corasick algorithm
        /// </summary>
        public Trie OutputLink { get; private set; }

        /// <summary>
        /// Initializes a new trie node
        /// </summary>
        public Trie()
        {
            Children = new Dictionary<char, Trie>();
            Length = 0;
            IsWord = false;
            SuffixLink = null;
            OutputLink = null;
        }

        /// <summary>
        /// Adds a word to the trie
        /// </summary>
        /// <param name="text">The word to add</param>
        public void Add(string text)
        {
            Trie currentNode = this;

            foreach (char c in text)
            {
                // Create new node if character doesn't exist
                if (!currentNode.Children.ContainsKey(c))
                {
                    Trie newNode = new Trie();
                    newNode.Length = currentNode.Length + 1;
                    currentNode.Children.Add(c, newNode);
                }
                currentNode = currentNode.Children[c];
            }

            // Mark end of word
            currentNode.IsWord = true;
        }

        /// <summary>
        /// Follows a character through the trie using suffix links when needed
        /// </summary>
        /// <param name="currentNode">Current node in the trie</param>
        /// <param name="label">Character to follow</param>
        /// <returns>The node reached by following the character</returns>
        private static Trie FollowCharacter(Trie currentNode, char label)
        {
            // If current node has the character as child, return it
            if (currentNode.Children.ContainsKey(label))
            {
                return currentNode.Children[label];
            }

            // If at root with no suffix link, stay at root
            if (currentNode.SuffixLink == null)
            {
                return currentNode;
            }

            // Recursively follow suffix links
            return FollowCharacter(currentNode.SuffixLink, label);
        }

        /// <summary>
        /// Sets all suffix and output links in the trie using BFS
        /// </summary>
        /// <param name="root">The root of the trie</param>
        public static void SetAllLinks(Trie root)
        {
            Queue<Trie> queue = new Queue<Trie>();

            // Root has no suffix or output links
            root.SuffixLink = null;
            root.OutputLink = null;

            // Initialize queue with root's children
            foreach (var child in root.Children.Values)
            {
                // Root's children have suffix links back to root
                child.SuffixLink = root;
                queue.Enqueue(child);
            }

            // Process nodes in BFS order
            while (queue.Count > 0)
            {
                Trie currentNode = queue.Dequeue();

                // Set suffix links for all children
                foreach (var kvp in currentNode.Children)
                {
                    char label = kvp.Key;
                    Trie childNode = kvp.Value;

                    // Find where suffix link should point
                    childNode.SuffixLink = FollowCharacter(currentNode.SuffixLink, label);
                    queue.Enqueue(childNode);
                }

                // Set output link - either to suffix link if it's a word,
                // or to suffix link's output link otherwise
                if (currentNode.SuffixLink.IsWord)
                {
                    currentNode.OutputLink = currentNode.SuffixLink;
                }
                else
                {
                    currentNode.OutputLink = currentNode.SuffixLink.OutputLink;
                }
            }
        }

        /// <summary>
        /// Finds all dictionary words in the given text
        /// </summary>
        /// <param name="root">Root of the trie</param>
        /// <param name="text">Text to search</param>
        /// <returns>List of all found words</returns>
        public static List<string> FindMatches(Trie root, string text)
        {
            List<string> matches = new List<string>();
            Trie currentNode = root;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                // Follow character through trie using suffix links if needed
                currentNode = FollowCharacter(currentNode, c);

                // If current node is a word, add it to matches
                if (currentNode.IsWord)
                {
                    int startIndex = i - currentNode.Length + 1;
                    matches.Add(text.Substring(startIndex, currentNode.Length));
                }

                // Follow output links to find any additional matches
                Trie outputNode = currentNode.OutputLink;
                while (outputNode != null)
                {
                    int startIndex = i - outputNode.Length + 1;
                    matches.Add(text.Substring(startIndex, outputNode.Length));
                    outputNode = outputNode.OutputLink;
                }
            }

            return matches;
        }
    }
}