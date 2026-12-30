public class WordDictionary {
    
    private class CharTree{

        private CharTreeNode _head;

        private class CharTreeNode{
            char _value;
            Dictionary<char, CharTreeNode> _children;
            bool _tail = false;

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

                if(word.Length == 0) return false;
                
                int index = 1;
                if(_value == '\0') index = 0;
                
                bool returned = false;
                //Console.WriteLine($"Attempting match {word[0]}");
                if(word[0] == '.' || word[0] == _value || _value == '\0'){
                    //Console.WriteLine($"Matching {word[0]} => {_value}");
                    string newWord = word.Substring(index, word.Length-index);
                    
                    if(newWord.Length == 0){
                        //Console.WriteLine("Reached end of word, returning tail");
                        return _tail;
                    }

                    if(newWord.Length > 0 && _children.Count == 0){
                        //Console.WriteLine("Reached end of the tree, but there's still word, returning false.");
                        return false;
                    }

                    foreach(CharTreeNode child in _children.Values){
                        returned = child.SearchWord(newWord);
                        if(returned) return true;
                    }
                    
                    return returned;
                
                }else{
                    return false;
                }
            }

            public void SetTail(bool tailState){
                _tail = tailState;
            }
        }

        public CharTree(){
            _head = new CharTreeNode('\0');
        }

        public void AddWord(string word){
            CharTreeNode currentNode = _head;
            for(int i = 0; i < word.Length; i++){
                CharTreeNode child = currentNode.AddChildren(word[i]);
                if(i == word.Length - 1) child.SetTail(true);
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
