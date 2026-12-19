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

    public static int[] SumaOjetivoDiccionario(int[]numeros, int objetivo)
    {

        //Crearemos el diccionario para guardar los valores
        var diccionario= new Dictionary<int, int>();

        /*
            Algoritmo:
            COn un bucle for iremos recorriendo el arreglo de numeros
            (asumiendo un arrary [1,2,3] y objetivo 4)
            iremos comparando los valores extraidos del arreglo 
            con las claves almacenadas en el diccionario, si coinciden entonces significa que ya encontramos el valor que falta para 
            llegar al objetivo, sino coincide entonces solo lo almacenamores en el diccionario.
        */

        for(int i=0; i<numeros.Length; i++ ){
            
            int IndiceActual=i;
            int Diferencia= objetivo-numeros[i];

            //Si el numero actual coincide con alguna diferencia guardada
            if (diccionario.ContainsKey(numeros[i]))
            {
                //Entonces obtenemos el valor que corresponde a la clave que coincide con la diferencia
                int indice=diccionario[numeros[i]];

                //Retornamos las posiciones
                return new int []{indice, IndiceActual};
            }else{
                //Si no, almacenamos un registro en el diccionario, diferencia sera la clave e "i" sera su valor
                diccionario[Diferencia]=i;
            }

        }    

        //Si no se encontro a lo largo del bucle, entonces retornaremos {-1,-1}
        return new int[] {-1,-1};  

    }


}

