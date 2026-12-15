// resolução 1 do exercicio Two Sum do Leetcode (72 ms,Beats 9.68%)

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

// resolução 2 do exercicio Two Sum do Leetcode (63 ms,Beats 10.67%)

class Solution {
public:
    vector<int> twoSum(vector<int>& nums, int target) {
        vector <int> solu(2);
        for (int i = 0;i<nums.size()-1;i++){
            for(int j = i+1; j<=nums.size()-1;j++){

                if(nums[i] + nums[j] == target){
                    solu[0] = i;
                    solu[1] = j;
                }

            }

        }
        return solu;
    }
};
