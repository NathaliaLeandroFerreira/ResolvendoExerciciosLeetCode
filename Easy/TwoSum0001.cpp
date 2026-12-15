// resolução do exercicio Two Sum do Leetcode

#include <vector>

class Solution {
public:
    vector<int> twoSum(vector<int>& nums, int target) {
        vector <int> solu(2);
        bool achou = false;
        int i =0;
        

        while (i<nums.size()-1 && !achou){
            int j=i+1;
            while(j<=nums.size()-1 && !achou ){
                if(nums[i]+nums[j] == target){
                    solu[0] = j;
                    solu[1] = i;
                    achou = true;
                }
                j++;
            }
            i++;
        }
        return solu;
}};
