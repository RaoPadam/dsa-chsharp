using System.IO.Pipelines;
int[] nums = {1, 2, 3, 4, 5};
int target = 9;

int[] result = FindTwoSum(nums, target);
if (result != null)
{
    Console.WriteLine($"Indices are {result[0]} and {result[1]}");
    Console.WriteLine($"Values are {nums[result[0]]} and {nums[result[1]]}");
}

int [] FindTwoSumOptimized(int[]nums, int target)
{

    Dictionary<int, int> dict = new Dictionary<int, int> ();

    for(int i =0;i<nums.Length;i++)
    {
        int complement = target - nums[i];
        if(dict.TryGetValue(complement, out int y))
        {
            return new  int [] {y,i};
        }
       dict[nums[i]]=i;     
    }    
    return Array.Empty<int>();
}

int[] FindTwoSum(int[]nums, int target)
{
    
for(int i=0;i<nums.Length; i++)
{
    for(int n=i+1;n<nums.Length;n++)
    {
       // int result = TwoSum(nums[i], nums[n]);      
        int result = nums[i]+nums[n];
    
        if (result == target)
        {   
            return new int[] {i,n};
        }  
    }        
}
    return Array.Empty<int>();
}




//CODE PATTERN                | TIME COMPLEXITY
//----------------------------|---------------
//Single loop                 | O(n)
//Two nested loops            | O(n²) 
//Three nested loops          | O(n³)
//Loop that halves each time  | O(log n)

