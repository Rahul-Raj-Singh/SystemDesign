using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace SystemDesign.ConsistentHashing;

public class ConsistentHashing
{
    private readonly List<StorageNode> _nodes = [];
    private readonly List<BigInteger> _nodesIndex = [];

    public ConsistentHashing(IList<StorageNode> nodes)
    {
        foreach (var node in nodes) 
            AddNode(node);
    }

    public int AddNode(StorageNode node)
    {
        var key = ComputeHash(node.Host);
        
        var index = _nodesIndex.BinarySearch(key);
        
        if (index >= 0)
            throw new ApplicationException("Hash conflict! Found another node with the same hash.");
        
        var indexToAdd =  ~index;
        
        // Data migration - move data from next node
        // that is now mapped to this new node
        
        _nodesIndex.Insert(indexToAdd, key);
        _nodes.Insert(indexToAdd, node);
        
        return indexToAdd;
    }

    public int RemoveNode(StorageNode node)
    {
        var key = ComputeHash(node.Host);
        
        var index = _nodesIndex.BinarySearch(key);
        
        if (index < 0)
            throw  new ApplicationException("Node to remove not found in the hash ring!");
        
        // Data migration - move ALL data from this node to next node
        
        _nodesIndex.RemoveAt(index);
        _nodes.RemoveAt(index);

        return index;
    }

    public StorageNode AssignNode(string data)
    {
        var key = ComputeHash(data);
        
        var index = _nodesIndex.BinarySearch(key);

        Console.WriteLine(">>> " + key);
        
        if (index >= 0) 
            return _nodes[index];
        
        index = ~index;
        
        return index == _nodes.Count ? _nodes[0] : _nodes[index];
    }

    public void Print()
    {
        Console.WriteLine("-----------------------");
        Console.WriteLine(string.Join(",", _nodes));
        Console.WriteLine(string.Join(",", _nodesIndex));
    }
    
    private static BigInteger ComputeHash(string input)
    {
        var hashInBytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        
        return new BigInteger(hashInBytes, isUnsigned: true, isBigEndian: true);
    }
}

public record StorageNode(string Name, string Host);