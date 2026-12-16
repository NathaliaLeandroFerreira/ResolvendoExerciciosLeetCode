// resolução do exercicio Polindrome Number - 9( Runtime 1ms Beats 100.00%)

public class Solution {
    public bool IsPalindrome(int x) {
        if(x<0){
            return false;
        }
       int y=x;
        int i= y % 10 ;
        y = y/10;
        while(y>0){
            i= i*10 + y %10;
            y = y/10; 
        }
        return i==x;

    }
}
