static class Ejercicio4
{
    public static int [] SumaObjetivo(int[] numeros, int objetivo)
    {
        int cantidad= numeros.Length;

        for (int i=0; i<cantidad; i++)
        {
            for(int j=i+1; j<cantidad; j++)
            {
                if (numeros[i] + numeros[j] == objetivo)
                {
                    return new int[]{i,j};
                }
            }
        }


        return new int[] {-1,-1};
    }


}