/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
 
public class Solution {
    public ListNode ReverseList(ListNode head) {
        return Flip(null, head);
    }

    public ListNode Flip(ListNode parent, ListNode node){
        if(node == null){
            Console.WriteLine("Reached end, returning...");
            return null;
        }
        Console.WriteLine($"Visiting {node.val}");
        var flipped = Flip(node, node.next);
        node.next = parent;
        if(flipped != null){
            //flipped.next = node;
            Console.WriteLine($"Returning... {flipped.val} -> {node.val} -> {(node.next != null ? node.next.val : "END")}");
            return flipped;
        }else{
            Console.WriteLine($"New Head:{node.val}");
            return node;
        }
    }

    
}
