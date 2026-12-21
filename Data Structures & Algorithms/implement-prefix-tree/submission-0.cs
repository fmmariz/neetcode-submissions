public class PrefixTree {

    public class TreeNode{
        public  Dictionary<char,TreeNode> children = new();
        public bool isTail = false;
        public char val;
        
        public TreeNode(char node){
            val = node;
        }

        public bool TryGetValue(char a, out TreeNode child){
            bool exists = children.TryGetValue(a, out TreeNode val);
            child = val;
            return exists;
        }

        public TreeNode AddChild(char a){
            TreeNode child = new TreeNode(a);
            children[a] = child;
            return children[a];
        }

    }

    private TreeNode head = null;

    public PrefixTree() {
        head = new TreeNode(' ');
    }
    
    public void Insert(string word) {
        Queue<char> q = new Queue<char>();
        foreach(char c in word){
            q.Enqueue(c);
        }
        TreeNode curNode = head;
        while(q.TryDequeue(out char c)){
            if(curNode.TryGetValue(c, out TreeNode val)){
                //Console.WriteLine($"{c} exist under {curNode.val}, traversing down.");
                curNode = val;
            }else{
                //Console.WriteLine($"{c} does not exist under {curNode.val}, adding.");
                curNode = curNode.AddChild(c);
            }
            if(q.Count == 0){
                curNode.isTail = true;
                //Console.WriteLine($"{c} is tail");
            }
        }
    }

    public bool Search(string word) {
        Queue<char> q = new Queue<char>();
        foreach(char c in word){
            q.Enqueue(c);
        }
        TreeNode curNode = head;
        while(q.TryDequeue(out char c)){
            if(curNode.TryGetValue(c, out TreeNode val)){
                curNode = val;
                if(q.Count == 0 && curNode.isTail){
                    //Console.WriteLine($"{curNode.val} is tail");
                    return true;
                }
            }else{
                return false;
            }
        }
        return false;
    }
    
    public bool StartsWith(string prefix) {
        Queue<char> q = new Queue<char>();
        foreach(char c in prefix){
            q.Enqueue(c);
        }
        TreeNode curNode = head;
        while(q.TryDequeue(out char c)){
            if(curNode.TryGetValue(c, out TreeNode val)){
                curNode = val;
            }else{
                return false;
            }
        }
        return true;
    }
}
