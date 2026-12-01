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
    public ListNode MergeKLists(ListNode[] lists) {
        var minHeap = new PriorityQueue<ListNode, int>();
        foreach (var l in lists) {
            if (l != null)
                minHeap.Enqueue(l, l.val);
        }
        ListNode dummy = new(-1);
        ListNode temp = dummy;

        while (minHeap.Count > 0) {
            minHeap.TryDequeue(out ListNode node, out int val);
            temp.next = node;
            if (node.next != null)
                minHeap.Enqueue(node.next, node.next.val);
            temp = temp.next;
        }
        return dummy.next;
    }
}