public class WordDictionary {
    
    private class CharTree{

        private CharTreeNode _head;

        private class CharTreeNode{
            char _value;
            Dictionary<char, CharTreeNode> _children;
            bool _leaf = false;

            public CharTreeNode(char value){
                _value = value;
                _children = new();
            }

            public CharTreeNode AddChildren(char childValue){
                if(_children.TryGetValue(childValue, out CharTreeNode node)) return node;
                _children[childValue] = new CharTreeNode(childValue);
                return _children[childValue];
            }

            public char GetValue(){
                return _value;
            }

            public bool SearchWord(string word){
                if(word.Length == 0){
                    Console.WriteLine("Empty word");
                    return false;
                }
                string newWord = word;
                if(_value != '\0') newWord = word.Substring(1,word.Length-1);

                if(newWord.Length == 0){
                    //Console.WriteLine($"Is new word a leaf?");
                    return _leaf;
                }

                if(_children.Count == 0){
                   //Console.WriteLine($"Reached the end of the tree but not of the word");
                    return false; 
                }

                if(newWord[0] == '.'){
                    //Console.WriteLine("'.' Found, matching any.");
                    return MatchAny(newWord);
                }else{
                    if(_children.TryGetValue(newWord[0], out CharTreeNode found)){
                        //Console.WriteLine($"{newWord[0]} children of {_value} found");
                        return found.SearchWord(newWord);
                    }
                }
                return false;
            }

            private bool MatchAny(string word){
                bool returned = false;
                foreach(CharTreeNode child in _children.Values){
                    returned = returned || child.SearchWord(word);                    
                    if(returned){
                        //Console.WriteLine($"Found solution with {word[0]} in {_value} children.");
                        return returned;
                    }
                }
                // Console.WriteLine($"Found solution with {word[0]} in {_value} children.");
                return returned;
            }

            public void SetTail(bool tailState){
                _leaf = tailState;
            }
        }

        public CharTree(){
            _head = new CharTreeNode('\0');
        }

        public void AddWord(string word){
            CharTreeNode currentNode = _head;
            for(int i = 0; i < word.Length; i++){
                CharTreeNode child = currentNode.AddChildren(word[i]);
                if(i == word.Length - 1){
                    child.SetTail(true);
                }
                currentNode = child;
            }
        }

        public bool SearchWord(string word){
            if(word.Length == 0) return true;
            return _head.SearchWord(word);
        }
    }

    CharTree _tree;

    public WordDictionary() {
        _tree = new CharTree();
    }
    
    public void AddWord(string word) {
        _tree.AddWord(word);
    }
    
    public bool Search(string word) {
        return _tree.SearchWord(word);
    }
}
