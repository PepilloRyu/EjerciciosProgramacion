/*
 * Ejercicio 1
 * Escribe un programa en el que se declaren las variables enteras x e y. Asígnales
 * los valores 144 y 999 respectivamente. A continuación, muestra por pantalla
 * el valor de cada variable, la suma, la resta, la división y la multiplicación.
*/

public class Ejercicio01
{
    public static void main(String[] args) 
    {
        int x = 144;
        int y = 999;
        int resultado;
        resultado = x + y;
        System.out.println("Valor x : " + x);
        System.out.println("Valor y : " + y);
        System.out.println("Resultado : " + resultado);
    }
}