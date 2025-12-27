# define array
nums = [1,2,3,4,5]

# define target
target = 9

# create a loop that goes through nums
# iterate through the loop
# create another loop runs relative to i
# add the i and j and check for target


for i in range(len(nums)):      
    for j in range(i+1,len(nums)):
        if nums[i] + nums [j] == target:
            print(f"val found {nums[i]} {nums [j] }")


# loop through array 
# cal complement
# if complement does not exist add val and index
# if complement exist get index

    map = {}

    for i in range(len(nums)) :
        complement = target - nums[i]
        if complement in map:
            print(f"val found : {nums[i]} {nums[complement]}")
            
        else :
            map[nums[i]] = i





