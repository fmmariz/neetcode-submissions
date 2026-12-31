public class Solution {

    public string Encode(IList<string> strs) {
        
        var sb = new StringBuilder();

        foreach(String msg in strs){
            sb.Append('\0'+$"{msg.Length}\0{msg}");
        }
        
        return sb.ToString();
    }

    public List<string> Decode(string s) {
        //Console.WriteLine(s);
        List<string> decoded = new();
        int previousBlankChar = -1;
        for(int i = 0; i < s.Length; i++){
            if(s[i] == '\0'){
                //Console.WriteLine(s[i]);
                if(previousBlankChar == -1){
                    previousBlankChar = i;
                }else{
                    //Console.WriteLine($"Found char: {s.Substring(previousBlankChar+1, i-(previousBlankChar+1))} [{previousBlankChar+1} -> {i}]");
                    int value = int.Parse(s.Substring(previousBlankChar+1, i-(previousBlankChar+1)));
                    decoded.Add(s.Substring(i+1, value));
                    //if(i+1 == value) decoded.Add("");
                    previousBlankChar = -1;
                }
            }
        }

        return decoded;
    }

}
