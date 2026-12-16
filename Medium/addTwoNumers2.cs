

//Resolucao 1 do exercicio addTwoNumers 2 do LeetCode - (1 ms,Beats 96.93%) ;

/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
        int carry = 0;
        int p = 0;
        int soma = 0;
        
       
       soma=l1.val+l2.val;
       carry = soma / 10;
       p = soma % 10;
      ListNode cabeca = new ListNode(p,null);
      ListNode aux = cabeca;
      l1= l1.next;
      l2 = l2.next;
      bool existel1 = l1 != null; 
      bool existel2 = l2 != null;
       while(existel1 || existel2){
            soma = 0;
            if(existel1){
                soma = l1.val;
                l1 = l1.next;
                existel1 = l1 != null;
            }
            if(existel2){
                soma = soma+ l2.val;
                l2 = l2.next;
                existel2 = l2 != null;
            }
            soma = soma+carry;
            carry = soma / 10;
            p = soma % 10;
            ListNode r = new ListNode(p,null);
            aux.next = r;
            aux = r;
       }
       if(carry != 0){
         ListNode r = new ListNode(carry,null);
         aux.next = r;
       }
       return cabeca;
}
};


//Resolucao 2 do exercicio addTwoNumers 2 do LeetCode - (reconstroi os numeros e depois realiza a soma,e depois coloca o numero invertido em uma lista de nós,
//porém não funciona para listas com muitos nós, pois a soma dos seus numeros causam overflow,portanto não foi aceito pelo LeetCode) ;
/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution {
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2) {
         int num1 = 0;
         int num2 = 0;
        if(l1 is not null){
            num1 = l1.val;
            l1 = l1.next;
             while(l1 is not null){
            num1 = num1*10 + l1.val;
            l1 = l1.next;
        }
        }
       
        if(l2 is not null){
            num2 = l2.val;
            l2 = l2.next;
             while(l2 is not null){
            num2 = num2*10 + l2.val;
            l2 = l2.next;
        }
        }
       
        int res = num1+num2;
        int x;
        if(res==0){
            ListNode cabeca = new ListNode(0,null);
            return cabeca;
        }else{
            x = res % 10;
            res = res / 10;
            ListNode cabeca = new ListNode(x,null);
            ListNode aux = cabeca;
            while(res > 0 ){
                x = res %10;
                ListNode y = new ListNode(x,null);
                aux.next = y;
                aux = y;
                res = res /10;
            }
            return cabeca;
        }


    }
}
