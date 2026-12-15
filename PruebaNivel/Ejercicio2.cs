//Encontrar los 2 valores mas grandes dentro de un arreglo


/*

-Defino dos variables primero y segundo
-con un for recorro el array
Dentro del for, 
si el valor de primero y segundo es cero..{
el primer valor lo tomo como el mayor de todos "primero"}

para la siguiente iteracion si el segundo valor esta vacio y es menor que el primero {entonces se llena el valor del segundo}
{si por el contrario el valor es mayor que el primero y el segundo esta vacio entonces... el valor del primero pasa a segundo y el 
nuevo valor pasa a primero}

luego en las demas iteraciones seria si el valor es mayor al segundo pero menor al primero entonces el valor se asigna a segundo
si el valor es mayor que el primero entonces el valor del primero pasa a segundo y el nuevo valor pasa a primero


*/

static class Ejercicio2
{
    public static (int, int) ValoresMasGrandes(int [] precios)
    {
        int primero =int.MinValue;
        int segundo= int.MinValue;

        for(int i=0; i<precios.Length; i++)
        {

            if(precios[i]>=primero)
            {
                segundo=primero;
                primero=precios[i];
            }

            else if(precios[i]>segundo)
            {
                segundo=precios[i];
            }
        


        }

        return (primero, segundo);
    }
}


/*
Aprendimos las tuplas (int, int), interpolacion de texto ($"{}")
la utilidad de int.MinValue, clases estaticas, public y como dotnet run ejecuta todo el proyecto 

*/
