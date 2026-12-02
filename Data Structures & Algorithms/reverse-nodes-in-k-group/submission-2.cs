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
    public ListNode ReverseKGroup(ListNode head, int k) {
        var dummy = new ListNode(0, head);
        ListNode groupPrev = dummy;

        while (true) {
            ListNode kth = GetKth(groupPrev, k);
            if (kth == null)
                break;
            var groupNext = kth.next;

            // reverse the List
            // Usually prev = null 
            // but in this scenario, we are reversing a part of the list.
            // So prev should be = `next` of the `kth` node
            // kth.next = groupNext
            ListNode prev = groupNext, cur = groupPrev.next;
            while (cur != groupNext) {
                var tmp = cur.next;
                cur.next = prev;
                prev = cur;
                cur = tmp;
            }
            // now groupPrev which was pointing to start now should point to end which is kth node 
            // now update groupPrev for the next iteration
            // groupPrev is the prev of the list which is now at the last - cause of reversing that part of the list
            ListNode temp = groupPrev.next;
            groupPrev.next = kth;
            groupPrev = temp;
        }
        return dummy.next;
    }

    public ListNode GetKth(ListNode cur, int k) {
        while (cur != null && k > 0) {
            cur = cur.next;
            k--;
        }
        return cur;
    }
}