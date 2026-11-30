

public class LinkedList {

    private Node first;

    public LinkedList() {
    }

    class Node{
        public int value;
        public Node next;

        public Node(int val){
            value = val;
        }
    }

    public int Get(int index) {
        if(first == null) return -1;
        
        Node pointer = first;
        for(int i = 0; i < index; i++){
            pointer = pointer.next;
            if(pointer == null) return -1;   
        }
        return pointer.value;
    }

    public void InsertHead(int val) {
        Node newHead = new Node(val);
        newHead.next = first;
        first = newHead;
    }

    public void InsertTail(int val) {
        if(first == null){
            first = new Node(val);
            return;
        }
        Node pointer = first;
        while(pointer.next != null){
            pointer = pointer.next;
        }
        pointer.next = new Node(val);
        Console.WriteLine($"{GetValues().Count}");
    }

    public bool Remove(int index) {
        if(first == null) return false;
        if(index == 0){
            first = first.next;
            return true;
        }

        Node pointer = first;
        Node previousPointer = null;
        for(int i = 0; i < index; i++){
            previousPointer = pointer;
            pointer = pointer.next;
            if(pointer == null) return false;
        }
        previousPointer.next = pointer.next;
        return true;
    }

    public List<int> GetValues() {
        List<int> values = new();
        Node pointer = first;
        while(pointer != null){
            values.Add(pointer.value);
            pointer = pointer.next;
        }
        return values;
    }
}