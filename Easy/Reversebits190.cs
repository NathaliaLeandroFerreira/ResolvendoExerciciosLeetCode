
// resolução do exercicio Reverse bits -190  (23 ms,Beats 60.37%)

public class Solution {
    public int ReverseBits(int n) {
        int resultado = 0;
        int parcial1;
        int parcial2;

        for(int i=31;i>=15;i--){
            parcial1 = n >>> 31-i;
            parcial1 = parcial1 << 31-i;
             parcial1 = parcial1 << i;
             parcial1 = parcial1 >>> 31-i;
             
             parcial2 = n << 31-i;
             parcial2 = parcial2 >>> 31-i;
             parcial2 = parcial2 >>> i;
             parcial2 = parcial2 << 31-i;

             resultado = resultado | parcial1 | parcial2; 
        }
        return resultado;
    }
};
