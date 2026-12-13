# Calculadora de dos números

Aplicación web sencilla que suma, resta, multiplica y divide dos números
capturados en pantalla.

## Cómo se usa

1. Captura el primer número.
2. Captura el segundo número.
3. Elige la operación: `+`, `−`, `×` o `÷`.
4. Pulsa **Calcular** y el resultado aparece debajo.

Si falta un número o intentas dividir entre cero, la aplicación muestra
un aviso en lugar del resultado.

## Tecnología

Proyecto en **C# (.NET 8)** en `Calculadora2Numeros/`:

- `Calculadora.cs` — la lógica: `Sumar`, `Restar`, `Multiplicar` y
  `Dividir` (con aviso si se divide entre cero).
- `Program.cs` — captura de los dos números y la operación en consola.

Para ejecutarlo: `dotnet run --project Calculadora2Numeros`

La página web (`index.html`, HTML/CSS/JavaScript sin dependencias) aplica
exactamente las mismas reglas y es la que se despliega en Netlify desde
este repositorio (`netlify.toml`).

Proyecto de Vicente Hernández — https://blog-vicente.netlify.app/
