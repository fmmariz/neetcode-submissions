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
    public void ReorderList(ListNode head) {
        Flip(head);
    }

    public void Flip(ListNode head){
        if(head == null || head.next == null || head.next.next == null) return;
        ListNode pointsToLast = GetPreviousToLast(head);
        ListNode last = pointsToLast.next;
        ListNode previousNext = head.next;
        head.next = last;
        pointsToLast.next = null;
        last.next = previousNext;
        Flip(previousNext);
    }

    public ListNode GetPreviousToLast(ListNode head){
        if(head.next.next == null) return head;
        return GetPreviousToLast(head.next);
    }
}
