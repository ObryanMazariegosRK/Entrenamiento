// See https://aka.ms/new-console-template for more information


//El reto: completa EsPalindromo para que devuelva true si la frase se lee igual al derecho 
//y al revés, ignorando espacios y mayúsculas.



/*

idea para resolverlo

1. pasar a minusculas
2. quitar espacios

3. bucle para recorrer cada letra e ingresarlo en un array

4. guardar el array

5. bucle para recorrer el array del final al principio e irlo comparando con cada una de las letras del array original
*/



//VERSION MIA!!!!
bool EsPalindromo(string frase){

    string minuscula= frase.ToLower();
    minuscula=minuscula.Replace(" ","");

    int largo=minuscula.Length;

    char[] version1= new char[largo];

    char[] version2=new char[largo];

    int j=0;

    //Almacenamos el array con texto en orden
    for(int i=0; i<largo; i++){
        version1[i]=minuscula[i];
    }
    //Almacenamos el array con el texto al reves
    for(int i=largo-1; i>=0;i--){
        version2[j]=minuscula[i];
        j=j+1;
        Console.WriteLine(j);
    }

    j=0;

    //Comparamos caracter por caracter
    for(int i=0; i<largo; i++){
        if(version1[i]!=version2[i]){
            return false;
        }

    }

    return true;

}

/*
Console.WriteLine(EsPalindromo("Anita lava la tina"));
Console.WriteLine(EsPalindromo("Hola mundo"));
Console.WriteLine(EsPalindromo("OSO"));
*/

//VERSION PRO DE LA IA
bool EsPalindromoIA(string frase)
{
    string minuscula=frase.ToLower().Replace(" ","");
    int inicio=0;
    int fin=minuscula.Length-1;

    while(inicio<fin){
        if (minuscula[inicio] != minuscula[fin])
        {
            return false;
        }

        inicio++;
        fin--;
    }
    return true;
}

/*
Console.WriteLine(EsPalindromoIA("Anita lava la tina"));
Console.WriteLine(EsPalindromoIA("Hola mundo"));
Console.WriteLine(EsPalindromoIA("OSO"));
*/

/*
APRENDIZAJES

1)los arrays se suelen declarar como char debido a que al escribir un string, este se almacena como un array de caracteres.

2)Los arrays se declaran fuera de los for para que puedan ser utilizado por otros bucles.

3)Al sumar j=j++; estamos sumando efectivamente pero en la siguiente iteración del bucle volver a decir cero, para sumar
dentro de un bucle un contador lo ideal es solo colocar j++ o j+=1 o j=j+1;

*/


//LLAMAMOS A LA FUNCION DEL EJERCICIO 2 
/*
var r1= Ejercicio2.ValoresMasGrandes(new int[]{150,900,300,899});
Console.WriteLine($"{r1.Item1} y {r1.Item2} con los dos valores más grandes xd");

var r2= Ejercicio2.ValoresMasGrandes(new int[] {50,20,80,10,60});
Console.WriteLine($"{r2.Item1} y {r2.Item2} son los valores más grande!!");

var r3 = Ejercicio2.ValoresMasGrandes(new int[] { 5, 3 });
Console.WriteLine($"{r3.Item1} y {r3.Item2}");  

var r4 = Ejercicio2.ValoresMasGrandes(new int[] { 900, 900, 300 });
Console.WriteLine($"{r4.Item1} y {r4.Item2}");  
*/

//PRUEBA DEL EJERCICIO 3
/*
Console.WriteLine(Ejercicio3.ValidarParentesis(""));
Console.WriteLine(Ejercicio3.ValidarParentesis("{[()]}"));    // True
Console.WriteLine(Ejercicio3.ValidarParentesis("([)]"));      // False
Console.WriteLine(Ejercicio3.ValidarParentesis("(("));        // False
Console.WriteLine(Ejercicio3.ValidarParentesis("())"));       // False
Console.WriteLine(Ejercicio3.ValidarParentesis("a(b)c[d]"));  // True
*/

//PRUEBA DEL EJERCICIO 4
/*
var r1= Ejercicio4.SumaObjetivo(new int []{2,7,11,15},9);
Console.WriteLine($"[{r1[0]},{r1[1]}]");

var r2= Ejercicio4.SumaObjetivo(new int []{3,2,4},6);
Console.WriteLine($"[{r2[0]},{r2[1]}]");

var r3= Ejercicio4.SumaObjetivo(new int[]{3,3},6);
Console.WriteLine($"[{r3[0]},{r3[1]}]");
*/

//AHORA PARA EL EJERCICIO 4 CON LA VERSION DE DICCIONARIO
/*
var r1= Ejercicio4.SumaOjetivoDiccionario(new int[]{2,7,11,15},100);
Console.WriteLine($"[{r1[0]},{r1[1]}]");

var r2= Ejercicio4.SumaOjetivoDiccionario(new int []{3,2,4},6);
Console.WriteLine($"[{r2[0]},{r2[1]}]");

var r3= Ejercicio4.SumaOjetivoDiccionario(new int[]{3,3},6);
Console.WriteLine($"[{r3[0]},{r3[1]}]");

*/

//EJERCICIO 5 
var arbol= new ArbolBinario();
int [] valores={50,30,70,20,40,60};
foreach(int v in valores)
{
    arbol.Insertar(v);
    Console.WriteLine("Inserción terminada");
}