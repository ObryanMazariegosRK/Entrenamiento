

static class Ejercicio3{

    public static bool ValidarParentesis(string frase){
        //Creamos la pila con su centinela, para que no se quede vacia y no de error 
        Stack<char> pila=new Stack<char>();

        //pila.Push('#');


        //Definimos un diccionario para saber el valor del cierre que le corresponde a cada apertura
        var pares= new Dictionary<char, char>()
        {
        {'(',')'},
        {'[',']'},
        {'{','}'}
        };

        //Ahora utilizaremos un bucle para recorrer todos los caracteres de la frase, si es 
        //apretura lo agregamos a la pila, si es cierre verificamos que el valor de la pila sea el mismo pero de apertura,
        //es decir que este en orden.

        foreach(char c in frase)
        {
            //si el valor que se ingresa corresponde con las llaves del diccionario se ingresara a la pila
            if (pares.ContainsKey(c))
            {
                pila.Push(c);
            }else if (pares.ContainsValue(c))//Si lo que ingresa es el valor de cierre es decir lo que se encuentra en value del diccionario
            {
                //Verificamos que el valor de la pila sea el mismo pero de apertura, es decir que este en orden
                if (pares[pila.Peek()] == c)
                {
                    pila.Pop();
                }
                else
                {
                    return false;
                }
                
            }
        }
        return true;
    
    }

}



