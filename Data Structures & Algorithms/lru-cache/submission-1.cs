public class Node {
    public int key;
    public int val;
    public Node next;
    public Node prev;
    public Node(int k = -1, int v = -1, Node n = null, Node p = null) {
        key = k;
        val = v;
        next = n;
        prev = p;
    }
}

public class LRUCache {
    public Dictionary<int, Node> nodeRef;
    public Node head, tail = null;
    public int cap = 1;

    public LRUCache(int capacity) {
        nodeRef = new();
        head = new Node();
        tail = new Node();
        head.next = tail;
        tail.prev = head;
        cap = capacity;
    }

    public int Get(int key) {
        // update the linkedlist to move it next to head
        if (!nodeRef.ContainsKey(key))
            return -1;

        var node = nodeRef[key];
        // if the next and prev of node are not null then we fill that gap
        node.prev.next = node.next;
        node.next.prev = node.prev;
        // now this node becomes the most recent used
        // so move it next to head
        node.next = head.next;
        node.prev = head;
        head.next.prev = node;
        head.next = node;
        return node.val;
    }

    public void Put(int key, int value) {
        if (!nodeRef.ContainsKey(key))
            nodeRef.Add(key, new Node(key, value));
        var node = nodeRef[key];
        node.val = value;
        // if the next and prev of node are not null then we fill that gap
        if (node.next != null)
            node.prev.next = node.next;
        if (node.prev != null)
            node.next.prev = node.prev;
        // now this node becomes the most recent used
        // so move it next to head
        node.next = head.next;
        node.prev = head;
        head.next.prev = node;
        head.next = node;

        // check for dict count. if greater than cap
        // remove the least recent used node, which will be prev of tail.
        if (nodeRef.Count > cap) {
            var remNode = tail.prev;
            nodeRef.Remove(remNode.key);
            tail.prev = tail.prev.prev;
            tail.prev.next = tail;
        }
    }
}
