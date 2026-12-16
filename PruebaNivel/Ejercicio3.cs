

static class Ejercicio3{

    public static bool ValidarParentesis(string frase){
        //Creamos la pila para guardar  las aperturas pendientes de cerrar
        Stack<char> pila=new Stack<char>();

      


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
            //si el valor que se ingresa corresponde con las claves del diccionario se ingresara a la pila
            if (pares.ContainsKey(c))
            {
                pila.Push(c);
                
            }else if(pila.Count==0 && pares.ContainsValue(c)){
                return false;
            }
            else if (pares.ContainsValue(c))//Si lo que ingresa es el valor de cierre es decir lo que se encuentra en value del diccionario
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

        /* Forma normal de verificarlo
        if (pila.Count == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
        */

        //Forma pro xd
        return pila.Count==0;

    
        
    
    }

}



