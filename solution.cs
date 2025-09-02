/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
public class Solution {
    public void postorder(TreeNode node, IList<int> list){
        if(node == null){
            return;
        }
        postorder(node.left, list);
        postorder(node.right, list);
        list.Add(node.val);
    }

    public IList<int> PostorderTraversal(TreeNode root) {
        List<int> list = new List<int>();
        postorder(root, list);
        return(list);
    }
}
