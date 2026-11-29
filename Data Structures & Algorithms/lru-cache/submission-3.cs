public class Node {
    public int key;
    public int val;
    public Node next;
    public Node prev;
    public Node(int k = -1, int v = -1) {
        key = k;
        val = v;
    }
}

public class LRUCache {
    public Dictionary<int, Node> cache;
    public Node head, tail = null;
    public int cap = 1;

    public LRUCache(int capacity) {
        cache = new();
        head = new Node();
        tail = new Node();
        head.next = tail;
        tail.prev = head;
        cap = capacity;
    }

    private void RemoveNode(Node node) {
        Node prev = node.prev;
        Node next = node.next;
        prev.next = next;
        next.prev = prev;
    }

    private void InsertNode(Node node) {
        node.next = head.next;
        node.prev = head;
        head.next.prev = node;
        head.next = node;
    }

    public int Get(int key) {
        if (!cache.ContainsKey(key))
            return -1;

        var node = cache[key];
        RemoveNode(node);
        InsertNode(node);
        return node.val;
    }

    public void Put(int key, int value) {
        if (cache.ContainsKey(key))
            RemoveNode(cache[key]);
        var newNode = new Node(key, value);
        cache[key] = newNode;
        InsertNode(newNode);

        if (cache.Count > cap) {
            var remNode = tail.prev;
            RemoveNode(remNode);
            cache.Remove(remNode.key);
        }
    }
}