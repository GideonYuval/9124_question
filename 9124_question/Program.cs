using System;

namespace _9124_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // Comprehensive Execution & Test Validation Harness
            // ==========================================

            Console.WriteLine("--- Testing 9124: PartitionNegatives ---");

            // Test 1: Mixed negative and non-negative values
            Node<int> l1 = Arr2List(new int[] { 0, 5, -2, 3, -7, 4 });
            Console.WriteLine($"\n1. Before: {l1}");
            PartitionNegatives(l1);
            Console.WriteLine($"   After:  Expected = 0->-2->-7->5->3->4, Actual = {l1}");

            // Test 2: Already partitioned (negatives first)
            Node<int> l2 = Arr2List(new int[] { 0, -4, -1, 2, 6, 0 });
            Console.WriteLine($"\n2. Before: {l2}");
            PartitionNegatives(l2);
            Console.WriteLine($"   After:  Expected = 0->-4->-1->2->6->0, Actual = {l2}");

            // Test 3: Negatives at the very end
            Node<int> l3 = Arr2List(new int[] { 0, 3, 8, 1, -5, -9 });
            Console.WriteLine($"\n3. Before: {l3}");
            PartitionNegatives(l3);
            Console.WriteLine($"   After:  Expected = 0->-5->-9->3->8->1, Actual = {l3}");

            // Test 4: No negative values
            Node<int> l4 = Arr2List(new int[] { 0, 2, 0, 7, 4 });
            Console.WriteLine($"\n4. Before: {l4}");
            PartitionNegatives(l4);
            Console.WriteLine($"   After:  Expected = 0->2->0->7->4, Actual = {l4}");

            // Test 5: Only negative values after head
            Node<int> l5 = Arr2List(new int[] { 0, -3, -8, -1 });
            Console.WriteLine($"\n5. Before: {l5}");
            PartitionNegatives(l5);
            Console.WriteLine($"   After:  Expected = 0->-3->-8->-1, Actual = {l5}");

            // Test 6: Only the dummy head node (0)
            Node<int> l6 = Arr2List(new int[] { 0 });
            Console.WriteLine($"\n6. Before: {l6}");
            PartitionNegatives(l6);
            Console.WriteLine($"   After:  Expected = 0, Actual = {l6}");
        }

        // Unified Array to List
        public static Node<T> Arr2List<T>(T[] arr)
        {
            if (arr == null || arr.Length == 0) return null;

            Node<T> head = new Node<T>(arr[0]);
            Node<T> last = head;

            for (int i = 1; i < arr.Length; i++)
            {
                last.SetNext(new Node<T>(arr[i]));
                last = last.GetNext();
            }

            return head;
        }

        // Given a linked list lst whose first node is guaranteed to be 0 (fixed head node).
        // Moves all negative nodes (< 0) to appear immediately after the first node (0),
        // followed by all non-negative nodes (>= 0).
        // Preserves the relative order of both the negative nodes and the non-negative nodes.
        // Constraints:
        //   - Do not use arrays or extra lists.
        // param : Node<int> (lst)
        // return : void
        // examples:
        //   Test 1: ->0->5->-2->3->-7->4  => ->0->-2->-7->5->3->4
        //   Test 2: ->0->-4->-1->2->6->0  => ->0->-4->-1->2->6->0
        //   Test 3: ->0->3->8->1->-5->-9  => ->0->-5->-9->3->8->1
        //   Test 4: ->0->2->0->7->4       => ->0->2->0->7->4
        //   Test 5: ->0->-3->-8->-1       => ->0->-3->-8->-1
        //   Test 6: ->0                   => ->0
        public static void PartitionNegatives(Node<int> lst)
        {

            
        }
    }
}