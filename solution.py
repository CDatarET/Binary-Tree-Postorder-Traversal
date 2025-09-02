# Definition for a binary tree node.
# class TreeNode(object):
#     def __init__(self, val=0, left=None, right=None):
#         self.val = val
#         self.left = left
#         self.right = right
class Solution(object):
    def postorder(self, node, arr):
        if(node == None):
            return
        self.postorder(node.left, arr)
        self.postorder(node.right, arr)
        arr.append(node.val)

    def postorderTraversal(self, root):
        """
        :type root: Optional[TreeNode]
        :rtype: List[int]
        """
        arr = []
        self.postorder(root, arr)
        return(arr)
