# Pseudocódigo y Arquitectura

**PROGRAMA 3: Cálculo de Regresión Lineal y Correlación · Fase de Diseño (PSP1)**  
Andrés Felipe Forero Florido | SENA - Ficha 3171695 | Instructor: Néstor Montaño | Lenguaje: C# 7.3

---

## ARQUITECTURAS

### 1. Capas

![Arquitectura en Capas](images/1_arquitectura_capas.png)

### 2. Diagrama de Clases

![Diagrama de Clases](images/2_diagrama_clases.png)

### 3. Diagrama de Flujo

![Diagrama de Flujo](images/3_diagrama_flujo.png)

#### 3.1 Diagrama de Flujo: Calcular(datos, xk)

![Diagrama de Flujo Calcular(datos, xk)](images/3_1_diagrama_flujo_calcular.png)

### 4. Consola

![Consola](images/4_consola.png)

---

## PSEUDOCÓDIGO

### Modelos de datos (ParObservacion y ResultadoRegresion)

```text
CLASE ParObservacion
  X, Y (real)

  CONSTRUCTOR ParObservacion(x, y):
    X = x
    Y = y
FIN

CLASE ResultadoRegresion
  N (entero)
  Beta0, Beta1, R, R2, Xk, YkEstimado (real)
FIN
```

### Motor Estadístico (Reglas de cálculo)

```text
FUNCIÓN Proyectar(beta0, beta1, xk) → real
  devolver beta0 + (beta1 * xk)
FIN

FUNCIÓN Calcular(datos, xk) → ResultadoRegresion o nulo
  n = cantidad(datos)
  si n < 2:
    devolver nulo

  sumX = 0; sumY = 0; sumXY = 0; sumX2 = 0; sumY2 = 0
  para cada par en datos:
    sumX  = sumX  + par.X
    sumY  = sumY  + par.Y
    sumXY = sumXY + (par.X * par.Y)
    sumX2 = sumX2 + (par.X * par.X)
    sumY2 = sumY2 + (par.Y * par.Y)

  mediaX = sumX / n
  mediaY = sumY / n
  denomX = sumX2 - (n * mediaX * mediaX)
  denomY = sumY2 - (n * mediaY * mediaY)

  si denomX == 0:
    devolver nulo

  beta1 = (sumXY - (n * mediaX * mediaY)) / denomX
  beta0 = mediaY - (beta1 * mediaX)

  si denomY == 0:
    r = 0
  sino:
    r = (sumXY - (n * mediaX * mediaY)) / raiz(denomX * denomY)

  r2 = r * r
  yk = Proyectar(beta0, beta1, xk)

  devolver nuevo ResultadoRegresion(n, beta0, beta1, r, r2, xk, yk)
FIN
```

### Analizador de Regresión (Lógica y lectura de archivo)

```text
CLASE AnalizadorRegresion
  Observaciones = lista vacía de ParObservacion

  PROCEDIMIENTO AgregarPar(x, y):
    Observaciones.agregar(nuevo ParObservacion(x, y))

  FUNCIÓN CargarArchivo(ruta) → booleano
    si el archivo no existe:
      devolver falso
    para cada linea en leer_lineas(ruta):
      si linea está vacía: continuar
      separar linea por coma, punto y coma o espacio en [x, y]
      si ambos son números válidos:
        AgregarPar(x, y)
    devolver verdadero

  FUNCIÓN Ejecutar(xk) → ResultadoRegresion o nulo
    devolver MotorEstadistico.Calcular(Observaciones, xk)
FIN
```

### Impresor de Resultados y Programa Principal

```text
PROCEDIMIENTO Imprimir(res)
  mostrar "--------------------------------------------------"
  mostrar "Pares válidos (n)  : ", res.N
  mostrar "Intercepto (Beta 0): ", formatear(res.Beta0, 4)
  mostrar "Pendiente  (Beta 1): ", formatear(res.Beta1, 4)
  mostrar "Correlación (r)    : ", formatear(res.R, 4)
  mostrar "Determinación (r²): ", formatear(res.R2, 4)
  mostrar "Proyección (ŷk)    : ", formatear(res.YkEstimado, 4)
  mostrar "--------------------------------------------------"
FIN

PROCEDIMIENTO Principal(args)
  mostrar "=== Programa 3: Regresión Lineal y Correlación ==="
  analizador = nuevo AnalizadorRegresion()

  // 1. Cargar datos por teclado (opción 1) o archivo (opción 2)
  // 2. Verificar mínimo 2 pares válidos
  si cantidad(analizador.Observaciones) < 2:
    mostrar "Error: se requieren al menos 2 pares válidos."
    terminar

  // 3. Solicitar y validar valor xk
  si no PedirDouble("Valor de proyección xk: ", xk):
    mostrar "Error: valor xk inválido."
    terminar

  // 4. Calcular y mostrar resultados
  resultado = analizador.Ejecutar(xk)
  si resultado es nulo:
    mostrar "Error: no se puede calcular (todos los xi son iguales)."
    terminar

  ImpresorResultados.Imprimir(resultado)
FIN
```
