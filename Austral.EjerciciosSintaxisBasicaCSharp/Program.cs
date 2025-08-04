// =====================
// 1. Variables y Tipos
// =====================

// a) Declarar una variable con el nombre de una empresa y mostrarla por consola.

/* string empresa = "FitPulse"; 
 Console.WriteLine(empresa);

 b) Declarar una variable con la cantidad de empleados y mostrarla por consola.

 int cantidadDeEmpleados = 3;
 Console.WriteLine(cantidadDeEmpleados);

 c) Declarar una variable decimal con el ingreso mensual estimado.

 decimal ingresoMensualEstimado = 870000.592M;
 Console.WriteLine(ingresoMensualEstimado);
 d) Mostrar por consola un mensaje que diga el nombre de la empresa, cantidad e empleados e ingreso.

 Console.WriteLine(empresa +" "+ cantidadDeEmpleados + " " + ingresoMensualEstimado); */


// ==============
// 2. Operadores
// ==============

/* a) Declarar dos precios de productos y calcular el total de los dos con IVA.

 int precioProductoUno = 10;
 int precioProductoDos = 15;
 double resultado = precioProductoUno + precioProductoDos * 0.21;
 Console.WriteLine(resultado);



 b) En base a la siguiente variable -> int ingresoAnual = 1500;
    Hacer otra variable que represente el ingreso mensual y mostrarla por consola.
 int ingresoAnual = 1500;
 int ingresoMensual = ingresoAnual / 12;
 Console.WriteLine(ingresoMensual);

 c) Crear una variable que represente si el ingreso anual es mayor a 1000 o no.
Console.WriteLine(ingresoAnual > 1000);

 d) Calcular cuánto gana una empresa por mes si su ingreso anual es 1500
    y tiene que pagar 12% de impuestos al estado.

 double ingresoAnualConImpuestos= ingresoAnual * 0.12;
 Console.WriteLine(ingresoAnualConImpuestos); */


// ==========================
// 3. Estructuras de Control
// ==========================

/* a) En base a la cantidad de empleados de una empresa, mostrar por consola el tamaño de la misma:
     - Si tiene 10 o menos empleados → "Startup"
     - Si tiene Entre 11 y 50 → "Pyme"
     - Si tiene más de 50 → "Big"

 int cantidadDeEMpleados = 55;
 if (cantidadDeEMpleados < 10)
 {
    Console.WriteLine("La empresa es una Startup");
}
 if (cantidadDeEMpleados>11 && cantidadDeEMpleados < 50)
 {
   Console.WriteLine("La empresa es una Pyme");
}
 else
 {
    Console.WriteLine("La empreas es una Big");
 }

 b) En base al monto de inversión de una empresa, clasificar la inversión como:
     - Si es menor a 10,000 → "Baja"
     - Si está entre 10,000 y 100,000 → "Media"
     - Si es mayor a 100,000 → "Alta"

int montoDeLaInversionDeUnaEmpresa = 55000;
 if (montoDeLaInversionDeUnaEmpresa < 100000)
 {
    Console.WriteLine("El monto de la inversion de la empresa es  bajo");
 }
 if (montoDeLaInversionDeUnaEmpresa > 10000 && montoDeLaInversionDeUnaEmpresa < 100000)
{
    Console.WriteLine("El monto de la inversion de la emprsa es medio");
 }
 else
 {
     Console.WriteLine("El monto de la inversion de la empresa es alto");
 }

 c) Según el tipo de cliente ("mayorista" o "minorista"), mostrar el precio final de un producto con descuento si corresponde:
     - Si es mayorista → 20% de descuento
     - Si es minorista → 50% de descuento
     - Si es cliente final -> 80% de descuento  
string TipoDeCliente = "Cliente ";
switch (TipoDeCliente)
{
    case "Minorista":
        Console.WriteLine("El minorista paga el precio completo");
        break;
    case "Mayorista":
        Console.WriteLine("El mayorista tiene un 20% de descuento ");
        break;
    case "Cliente final":
        Console.WriteLine("El cliente final tiene un 80% de descuento ");
        break;    
    default:
        Console.WriteLine("no existe el tipo de cliente"); 
        break;
} */

// d) Una distribuidora tiene 20 unidades de cerveza en stock. Un cliente solicita 25 unidades.
//    Verificar si hay suficiente stock para concretar la venta:
//     - Si alcanza, mostrar por consola: "Venta confirmada. Cervezas en stock suficientes."
//     - Si no alcanza, mostrar: "No hay suficientes cervezas en stock. Faltan X unidades."
//       (donde X debe calcularse dinámicamente en base a las variables)




// ==========
// 4. Bucles
// ==========

// a) Mostrar los primeros 10 números naturales usando un for.
/* for(int i = 1;i<11; i++)
{
  Console.WriteLine(i);
}
*/
// b) Dado este array que representa las ventas de una empresa:
//    int[] ventasMensuales = { 1000, 1200, 950, 1100 };
//    Sumar las ventas mensuales con un foreach y mostrar el total por consola.
/* int ventasTotales = 0;
foreach (int venta in ventasMensuales)
{
    ventasTotales = ventasTotales + venta; 
}
Console.WriteLine(ventasTotales);
*/
// c) Hacer una cuenta regresiva del 5 al 1 con while.


// d) Simular un login: pedir usuario hasta que ingrese "admin" con do-while.
string usuario;
int numeroDeReintentos = 0;
int maxDeReintentos = 5;
bool ingresoConcedido= false;
do
{
    Console.WriteLine("ingrese el usuario:");
    usuario = Console.ReadLine();
    if (usuario == "admin")
    {
        ingresoConcedido=true;
        break;
    }
    else
    {
        numeroDeReintentos++;
        Console.WriteLine("Usuario incorrecto. Intentos restantes: " + (maxDeReintentos - numeroDeReintentos));
    }
} while (numeroDeReintentos<maxDeReintentos);

if (ingresoConcedido)
{
    Console.WriteLine("bien ahi entraste");
}
else
{
    Console.WriteLine("no entraste maquina");
}


// =============
// 5. Funciones
// =============

// a) Crear una función que reciba el ingreso mensual y devuelva el anual.
//    Llamar a la función y mostrar el resultado en consola.

// b) Crear una función que reciba una edad y devuelva si es mayor o menor de edad.
//    Llamar a la función y mostrar el resultado en consola.

// c) Crear una función que reciba el precio y el tipo de cliente y devuelva el precio final con o sin descuento.
//    Llamar a la función y mostrar el resultado en consola.


// ===================
// 6. Listas y arrays
// ===================

// a) Crear un array con nombres de 3 productos y mostrarlos por consola.

// b) Crear un array con los ingresos trimestrales (double) y calcular el total anual.

// c) Mostrar el producto más vendido de un array con cantidades vendidas.

// d) Crear una lista de precios y calcular el promedio.
//    Usar List<double> para practicar con listas.
