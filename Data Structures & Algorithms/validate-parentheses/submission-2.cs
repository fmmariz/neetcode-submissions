public class Solution {
    public bool IsValid(string s) {
        Stack<char> parenthesis = new();
        foreach(char a in s){
            if(a == '(' ||
            a == '{' ||
            a == '['){
                parenthesis.Push(a);
                Console.WriteLine($"Adding {a}");
            }else{
                if(parenthesis.TryPeek(out char top)){
                    if((a == ']' && top == '[') || (a == ')' && top == '(') || (a == '}' && top == '{')){
                        Console.WriteLine($"Removing {a}");
                        parenthesis.Pop();
                    }else{
                        Console.WriteLine($"{a} != {parenthesis.Peek()}");
                        return false;
                    }
                }else{
                    return false;
                }
            }
        }
        return parenthesis.Count == 0;
    }
}
