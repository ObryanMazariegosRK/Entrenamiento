class Nodo
{
    
    public int Valor;
    public Nodo? Izquierda;
    public Nodo? Derecho;

    public Nodo(int valor)
    {
        Valor=valor;
    }

}

class ArbolBinario
{
    
    private Nodo? raiz;

    public void Insertar(int valor)
    {

        if (raiz == null)
        {
            raiz=new Nodo(valor);
            return;
        }

        var nodoInsertar=new Nodo(valor);
        var posicionActual=raiz;

        while (true)
        {


            if (nodoInsertar.Valor <= posicionActual.Valor)
            {
                if (posicionActual.Izquierda ==null)
                {
                    posicionActual.Izquierda=nodoInsertar;
                    return;
                }
                else
                {
                    posicionActual=posicionActual.Izquierda;
                }   
            }else if (nodoInsertar.Valor > posicionActual.Valor)
            {
                if (posicionActual.Derecho == null)
                {
                    posicionActual.Derecho=nodoInsertar;
                    return;
                }
                else
                {
                    posicionActual=posicionActual.Derecho;
                }
            }


        }

    }

    public void RecorridoInOrden()
    {
        

    }

    public int Altura()
    {
        
        return 0;
    }

}